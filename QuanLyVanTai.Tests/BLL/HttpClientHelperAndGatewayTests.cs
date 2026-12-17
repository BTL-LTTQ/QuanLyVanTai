using System.Net;
using System.Text;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class HttpClientHelperAndGatewayTests
    {
        private sealed class FakeTimeProvider : TimeProvider
        {
            private DateTimeOffset _utcNow;

            public FakeTimeProvider(DateTimeOffset initialUtcNow)
            {
                _utcNow = initialUtcNow;
            }

            public override DateTimeOffset GetUtcNow() => _utcNow;

            public void Advance(TimeSpan delta) => _utcNow = _utcNow.Add(delta);
        }

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>> _responder;
            public int CallCount { get; private set; }
            public List<Uri?> RequestUris { get; } = new();

            public StubHttpMessageHandler(Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>> responder)
            {
                _responder = responder;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                CallCount++;
                RequestUris.Add(request.RequestUri);
                return _responder(request, CallCount, cancellationToken);
            }
        }

        [Fact]
        public void Gateways_ConfigureBaseAddressFromConfig()
        {
            var vnPay = new VnPayGatewayService(new VnPayConfig
            {
                QueryUrl = "https://sandbox.vnpayment.vn/merchant_webapi/api/transaction"
            });
            var moMo = new MoMoGatewayService(new MoMoConfig
            {
                BaseUrl = "https://test-payment.momo.vn/v2/gateway/api/create",
                QueryUrl = "https://test-payment.momo.vn/v2/gateway/api/query"
            });

            Assert.Equal(new Uri("https://sandbox.vnpayment.vn/"), vnPay.BaseAddress);
            Assert.Equal(new Uri("https://test-payment.momo.vn/"), moMo.BaseAddress);
        }

        [Fact]
        public async Task Retry_SucceedsAfterTwo5xxResponses()
        {
            var handler = new StubHttpMessageHandler((_, attempt, _) =>
            {
                if (attempt <= 2)
                {
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                    {
                        Content = new StringContent("{\"error\":\"temporary\"}")
                    });
                }

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"vnp_ResponseCode\":\"00\"}", Encoding.UTF8, "application/json")
                });
            });

            var options = new HttpClientRetryOptions
            {
                MaxRetries = 3,
                BaseDelay = TimeSpan.FromMilliseconds(5),
                UseJitter = false
            };
            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client, options);
            var service = new VnPayGatewayService(new VnPayConfig(), null, helper);

            var result = await service.QueryTransactionStatusAsync("ORD-RETRY-2", "TX-01");

            Assert.True(result.Success);
            Assert.Equal("00", result.ResponseCode);
            Assert.Equal(3, handler.CallCount);
        }

        [Fact]
        public async Task Retry_DoesNotRetry4xxBusinessError()
        {
            var handler = new StubHttpMessageHandler((_, _, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent("{\"message\":\"invalid order\"}", Encoding.UTF8, "application/json")
                }));

            var options = new HttpClientRetryOptions
            {
                MaxRetries = 3,
                BaseDelay = TimeSpan.FromMilliseconds(5),
                UseJitter = false
            };
            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client, options);
            var service = new MoMoGatewayService(new MoMoConfig(), null, helper);

            var result = await service.QueryTransactionStatusAsync("ORD-400", "TX-400");

            Assert.False(result.Success);
            Assert.Equal("400", result.ResponseCode);
            Assert.Equal(1, handler.CallCount);
        }

        [Fact]
        public async Task Retry_Retries429AndNetworkException_ReturnsErrorWhenExhausted()
        {
            var handler = new StubHttpMessageHandler((_, attempt, _) =>
            {
                if (attempt == 1)
                {
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests));
                }

                throw new HttpRequestException("Simulated network drop");
            });

            var options = new HttpClientRetryOptions
            {
                MaxRetries = 3,
                BaseDelay = TimeSpan.FromMilliseconds(5),
                UseJitter = false
            };
            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client, options);
            var service = new VnPayGatewayService(new VnPayConfig(), null, helper);

            var result = await service.QueryTransactionStatusAsync("ORD-EXHAUST", "TX-EXHAUST");

            Assert.False(result.Success);
            Assert.Equal("NETWORK_ERROR", result.ResponseCode);
            Assert.Equal(4, handler.CallCount); // 1 initial + 3 retries
        }

        [Fact]
        public async Task Retry_WhenAllAttemptsTimeout_ReturnsTimeoutError()
        {
            var handler = new StubHttpMessageHandler(async (_, _, ct) =>
            {
                await Task.Delay(TimeSpan.FromSeconds(5), ct);
                return new HttpResponseMessage(HttpStatusCode.OK);
            });

            var options = new HttpClientRetryOptions
            {
                MaxRetries = 2,
                BaseDelay = TimeSpan.FromMilliseconds(5),
                RequestTimeout = TimeSpan.FromMilliseconds(25),
                UseJitter = false
            };
            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client, options);
            var service = new MoMoGatewayService(new MoMoConfig(), null, helper);

            var result = await service.QueryTransactionStatusAsync("ORD-TIMEOUT", "TX-TIMEOUT");

            Assert.False(result.Success);
            Assert.Equal("TIMEOUT", result.ResponseCode);
            Assert.Equal(3, handler.CallCount);
        }

        [Fact]
        public async Task Retry_WhenCallerCancelsDuringBackoff_StopsImmediately()
        {
            using var cts = new CancellationTokenSource();
            var handler = new StubHttpMessageHandler((_, _, _) =>
            {
                cts.Cancel();
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            });

            var options = new HttpClientRetryOptions
            {
                MaxRetries = 3,
                BaseDelay = TimeSpan.FromSeconds(5),
                UseJitter = false
            };
            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client, options);
            var service = new VnPayGatewayService(new VnPayConfig(), null, helper);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                service.QueryTransactionStatusAsync("ORD-CANCEL", "TX-CANCEL", bypassCache: false, cts.Token));

            Assert.Equal(1, handler.CallCount);
        }

        [Fact]
        public async Task Cache_HitDoesNotCallHttpSecondTime_ExpiresAfterTtl_AndBypassRefreshes()
        {
            var fakeTime = new FakeTimeProvider(new DateTimeOffset(2026, 12, 17, 6, 0, 0, TimeSpan.Zero));
            var handler = new StubHttpMessageHandler((_, attempt, _) =>
            {
                string body = $"{{\"resultCode\":0,\"attempt\":{attempt}}}";
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json")
                });
            });

            var options = new HttpClientRetryOptions
            {
                DefaultCacheTtl = TimeSpan.FromSeconds(30)
            };
            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client, options, fakeTime);
            var service = new MoMoGatewayService(new MoMoConfig(), null, helper);

            var first = await service.QueryTransactionStatusAsync("ORD-CACHE-1", "TX-1");
            var second = await service.QueryTransactionStatusAsync("ORD-CACHE-1", "TX-1");

            Assert.True(first.Success);
            Assert.Equal(first.RawData, second.RawData);
            Assert.Equal(1, handler.CallCount);

            // Bypass cache -> calls HTTP again
            var bypassed = await service.QueryTransactionStatusAsync("ORD-CACHE-1", "TX-1", bypassCache: true);
            Assert.Equal(2, handler.CallCount);
            Assert.Contains("\"attempt\":2", bypassed.RawData);

            // Advance past TTL -> calls HTTP again
            fakeTime.Advance(TimeSpan.FromSeconds(31));
            var afterExpiry = await service.QueryTransactionStatusAsync("ORD-CACHE-1", "TX-1");
            Assert.Equal(3, handler.CallCount);
            Assert.Contains("\"attempt\":3", afterExpiry.RawData);
        }

        [Fact]
        public async Task Cache_ConcurrentQueriesShareSingleHttpCall()
        {
            var handler = new StubHttpMessageHandler(async (_, _, ct) =>
            {
                await Task.Delay(30, ct);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"status\":\"ok\"}", Encoding.UTF8, "application/json")
                };
            });

            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client);
            var service = new VnPayGatewayService(new VnPayConfig(), null, helper);

            var tasks = Enumerable.Range(0, 6)
                .Select(_ => service.QueryTransactionStatusAsync("ORD-CONCURRENT", "TX-C1"))
                .ToArray();

            var results = await Task.WhenAll(tasks);

            Assert.All(results, r => Assert.True(r.Success));
            Assert.Equal(1, handler.CallCount);
        }

        [Fact]
        public async Task CreatePayment_IsNeverCached()
        {
            var handler = new StubHttpMessageHandler((_, attempt, _) =>
            {
                string body = $"{{\"resultCode\":0,\"payUrl\":\"https://test-payment.momo.vn/pay/{attempt}\"}}";
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json")
                });
            });

            using var client = new HttpClient(handler);
            var helper = new HttpClientHelper(client);
            var service = new MoMoGatewayService(new MoMoConfig(), null, helper);

            var req = new PaymentCreateRequestDto
            {
                Gateway = "MoMo",
                OrderCode = "MOMO-MUTATE-1",
                Amount = 100000m
            };

            var res1 = await service.CreatePaymentAsync(req);
            var res2 = await service.CreatePaymentAsync(req);

            Assert.Equal(2, handler.CallCount);
            Assert.NotEqual(res1.PaymentUrl, res2.PaymentUrl);
        }
    }
}
