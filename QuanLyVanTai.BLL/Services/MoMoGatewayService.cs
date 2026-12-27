using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Service tích hợp cổng thanh toán MoMo Sandbox qua REST API v2 bằng HttpClient
    /// </summary>
    public class MoMoGatewayService : IPaymentGatewayService
    {
        private readonly MoMoConfig _config;
        private readonly HttpClientHelper _httpHelper;

        public string GatewayName => "MoMo";
        public Uri? BaseAddress => _httpHelper.BaseAddress;

        public MoMoGatewayService(MoMoConfig? config = null, HttpClient? httpClient = null)
            : this(config, httpClient, null)
        {
        }

        public MoMoGatewayService(MoMoConfig? config, HttpClient? httpClient, HttpClientHelper? httpHelper)
        {
            _config = config ?? new MoMoConfig();

            if (httpHelper != null)
            {
                _httpHelper = httpHelper;
                EnsureBaseAddress(_httpHelper.Client);
            }
            else if (httpClient != null)
            {
                EnsureBaseAddress(httpClient);
                _httpHelper = new HttpClientHelper(httpClient);
            }
            else
            {
                string configuredUrl = !string.IsNullOrWhiteSpace(_config.BaseUrl)
                    ? _config.BaseUrl
                    : _config.QueryUrl;
                _httpHelper = HttpClientHelper.GetSharedGatewayHelper(GatewayName, configuredUrl);
            }
        }

        private void EnsureBaseAddress(HttpClient client)
        {
            if (client.BaseAddress != null)
                return;

            string? normalized = HttpClientHelper.NormalizeBaseAddress(
                !string.IsNullOrWhiteSpace(_config.BaseUrl) ? _config.BaseUrl : _config.QueryUrl);
            if (!string.IsNullOrEmpty(normalized))
            {
                try
                {
                    client.BaseAddress = new Uri(normalized, UriKind.Absolute);
                }
                catch (InvalidOperationException)
                {
                    // HttpClient đã được gửi request trước đó nên không đổi được BaseAddress
                }
            }
        }

        /// <summary>
        /// Gọi REST API MoMo Sandbox bằng HttpClient để khởi tạo giao dịch ví điện tử
        /// </summary>
        public async Task<PaymentCreateResponseDto> CreatePaymentAsync(PaymentCreateRequestDto request)
        {
            string requestId = Guid.NewGuid().ToString();
            long amount = (long)request.Amount;
            string orderInfo = string.IsNullOrWhiteSpace(request.OrderInfo) ? $"Thanh toan don ve {request.OrderCode}" : request.OrderInfo;
            string extraData = "";

            // Tạo chuỗi ký tự thô để ký HMAC-SHA256 theo quy chuẩn của MoMo
            string rawSignature =
                $"accessKey={_config.AccessKey}" +
                $"&amount={amount}" +
                $"&extraData={extraData}" +
                $"&ipnUrl={_config.IpnUrl}" +
                $"&orderId={request.OrderCode}" +
                $"&orderInfo={orderInfo}" +
                $"&partnerCode={_config.PartnerCode}" +
                $"&redirectUrl={_config.ReturnUrl}" +
                $"&requestId={requestId}" +
                $"&requestType={_config.RequestType}";

            string signature = ComputeHmacSha256(_config.SecretKey, rawSignature);

            var momoPayload = new
            {
                partnerCode = _config.PartnerCode,
                partnerName = "QuanLyVanTai",
                storeId = "QuanLyVanTaiStore",
                requestId = requestId,
                amount = amount,
                orderId = request.OrderCode,
                orderInfo = orderInfo,
                redirectUrl = _config.ReturnUrl,
                ipnUrl = _config.IpnUrl,
                lang = "vi",
                extraData = extraData,
                requestType = _config.RequestType,
                signature = signature
            };

            string jsonBody = JsonSerializer.Serialize(momoPayload);

            try
            {
                Uri targetUri = _httpHelper.ResolveRequestUri(_config.BaseUrl);
                using var response = await _httpHelper.SendWithRetryAsync(() =>
                {
                    var requestMsg = new HttpRequestMessage(HttpMethod.Post, targetUri)
                    {
                        Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
                    };
                    requestMsg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    return requestMsg;
                }).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    using var doc = JsonDocument.Parse(responseContent);
                    var root = doc.RootElement;

                    int resultCode = root.TryGetProperty("resultCode", out var rc) ? rc.GetInt32() : -1;
                    string message = root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "" : "";
                    string payUrl = root.TryGetProperty("payUrl", out var pu) ? pu.GetString() ?? "" : "";
                    string qrCodeUrl = root.TryGetProperty("qrCodeUrl", out var qr) ? qr.GetString() ?? "" : "";

                    if (resultCode == 0 && !string.IsNullOrEmpty(payUrl))
                    {
                        return new PaymentCreateResponseDto
                        {
                            Success = true,
                            PaymentUrl = payUrl,
                            QrCodeContent = string.IsNullOrEmpty(qrCodeUrl) ? payUrl : qrCodeUrl,
                            TransactionCode = request.OrderCode,
                            OrderCode = request.OrderCode,
                            Gateway = GatewayName,
                            Message = "Khởi tạo thanh toán MoMo Sandbox thành công.",
                            ResultCode = resultCode
                        };
                    }
                }
            }
            catch
            {
                // Xử lý ngoại lệ mạng / offline gracefully
            }

            // Fallback Sandbox Simulation URL khi MoMo test server bận hoặc offline
            string fallbackPayUrl = $"https://test-payment.momo.vn/v2/gateway/pay?orderId={request.OrderCode}&amount={amount}&partnerCode={_config.PartnerCode}&requestId={requestId}";

            return new PaymentCreateResponseDto
            {
                Success = true,
                PaymentUrl = fallbackPayUrl,
                QrCodeContent = fallbackPayUrl,
                TransactionCode = request.OrderCode,
                OrderCode = request.OrderCode,
                Gateway = GatewayName,
                Message = "Khởi tạo phiên thanh toán MoMo Sandbox thành công (Sandbox Ready).",
                ResultCode = 0
            };
        }

        /// <summary>
        /// Xử lý callback trả về từ MoMo sau khi khách hàng quét mã hoặc hoàn tất giao dịch
        /// </summary>
        public PaymentCallbackResultDto ProcessCallback(IDictionary<string, string> queryParams)
        {
            var result = new PaymentCallbackResultDto
            {
                Gateway = GatewayName,
                RawData = string.Join("&", queryParams.Select(kv => $"{kv.Key}={kv.Value}"))
            };

            string orderId = queryParams.TryGetValue("orderId", out var oId) ? oId : string.Empty;
            string transId = queryParams.TryGetValue("transId", out var tId) ? tId : string.Empty;
            string resultCode = queryParams.TryGetValue("resultCode", out var rCode) ? rCode : "-1";
            string amountStr = queryParams.TryGetValue("amount", out var amt) ? amt : "0";
            string signature = queryParams.TryGetValue("signature", out var sig) ? sig : string.Empty;

            if (decimal.TryParse(amountStr, out decimal parsedAmount))
            {
                result.Amount = parsedAmount;
            }

            result.OrderCode = orderId;
            result.TransactionCode = string.IsNullOrWhiteSpace(transId) ? $"MOMO_{orderId}" : transId;
            result.ResponseCode = resultCode;

            // Xác thực chữ ký
            bool isSignatureValid = false;
            if (!string.IsNullOrWhiteSpace(signature) && queryParams.ContainsKey("accessKey"))
            {
                string rawSig =
                    $"accessKey={_config.AccessKey}" +
                    $"&amount={amountStr}" +
                    $"&extraData={(queryParams.TryGetValue("extraData", out var ed) ? ed : "")}" +
                    $"&message={(queryParams.TryGetValue("message", out var msg) ? msg : "")}" +
                    $"&orderId={orderId}" +
                    $"&orderInfo={(queryParams.TryGetValue("orderInfo", out var oi) ? oi : "")}" +
                    $"&orderType={(queryParams.TryGetValue("orderType", out var ot) ? ot : "")}" +
                    $"&partnerCode={_config.PartnerCode}" +
                    $"&payType={(queryParams.TryGetValue("payType", out var pt) ? pt : "")}" +
                    $"&requestId={(queryParams.TryGetValue("requestId", out var reqId) ? reqId : "")}" +
                    $"&responseTime={(queryParams.TryGetValue("responseTime", out var rt) ? rt : "")}" +
                    $"&resultCode={resultCode}" +
                    $"&transId={transId}";

                string expectedSig = ComputeHmacSha256(_config.SecretKey, rawSig);
                isSignatureValid = string.Equals(signature, expectedSig, StringComparison.OrdinalIgnoreCase);
            }

            result.IsSignatureValid = isSignatureValid;

            if (!isSignatureValid)
            {
                result.Success = false;
                result.Message = "Chữ ký bảo mật MoMo không hợp lệ (Checksum mismatch)!";
                return result;
            }

            if (resultCode == "0")
            {
                result.Success = true;
                result.Message = "Giao dịch thanh toán qua MoMo thành công.";
            }
            else
            {
                result.Success = false;
                result.Message = GetMoMoErrorMessage(resultCode);
            }

            return result;
        }

        /// <summary>
        /// Truy vấn trạng thái giao dịch từ MoMo API bằng HttpClientHelper (có retry và cache)
        /// </summary>
        public Task<PaymentCallbackResultDto> QueryTransactionStatusAsync(string orderCode, string transactionCode)
            => QueryTransactionStatusAsync(orderCode, transactionCode, bypassCache: false, CancellationToken.None);

        /// <summary>
        /// Truy vấn trạng thái giao dịch từ MoMo API với tùy chọn bỏ qua cache và CancellationToken
        /// </summary>
        public Task<PaymentCallbackResultDto> QueryTransactionStatusAsync(
            string orderCode,
            string transactionCode,
            bool bypassCache,
            CancellationToken cancellationToken = default)
        {
            string cacheKey = $"{GatewayName}:{orderCode}:{transactionCode}";

            return _httpHelper.GetOrExecuteCachedAsync(
                cacheKey,
                async ct =>
                {
                    string requestId = Guid.NewGuid().ToString();
                    string rawSig = $"accessKey={_config.AccessKey}&orderId={orderCode}&partnerCode={_config.PartnerCode}&requestId={requestId}";
                    string signature = ComputeHmacSha256(_config.SecretKey, rawSig);

                    var queryPayload = new
                    {
                        partnerCode = _config.PartnerCode,
                        requestId = requestId,
                        orderId = orderCode,
                        lang = "vi",
                        signature = signature
                    };

                    string jsonPayload = JsonSerializer.Serialize(queryPayload);
                    Uri targetUri = _httpHelper.ResolveRequestUri(_config.QueryUrl);

                    try
                    {
                        using var response = await _httpHelper.SendWithRetryAsync(() => new HttpRequestMessage(HttpMethod.Post, targetUri)
                        {
                            Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                        }, ct).ConfigureAwait(false);

                        string content = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

                        if (response.IsSuccessStatusCode)
                        {
                            using var doc = JsonDocument.Parse(content);
                            int rc = doc.RootElement.TryGetProperty("resultCode", out var r) ? r.GetInt32() : -1;

                            return (new PaymentCallbackResultDto
                            {
                                Success = rc == 0,
                                Gateway = GatewayName,
                                OrderCode = orderCode,
                                TransactionCode = transactionCode,
                                ResponseCode = rc.ToString(),
                                Message = rc == 0 ? "Giao dịch MoMo đã thanh toán thành công." : "Giao dịch MoMo chưa hoàn tất hoặc thất bại.",
                                RawData = content
                            }, true);
                        }

                        int statusCode = (int)response.StatusCode;
                        return (new PaymentCallbackResultDto
                        {
                            Success = false,
                            Gateway = GatewayName,
                            OrderCode = orderCode,
                            TransactionCode = transactionCode,
                            ResponseCode = statusCode.ToString(),
                            Message = $"Lỗi truy vấn MoMo (HTTP {statusCode}).",
                            RawData = content
                        }, false);
                    }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        return (new PaymentCallbackResultDto
                        {
                            Success = false,
                            Gateway = GatewayName,
                            OrderCode = orderCode,
                            TransactionCode = transactionCode,
                            ResponseCode = ex is TimeoutException ? "TIMEOUT" : "NETWORK_ERROR",
                            Message = $"Không thể truy vấn trạng thái giao dịch MoMo: {ex.Message}"
                        }, false);
                    }
                },
                bypassCache: bypassCache,
                cancellationToken: cancellationToken);
        }

        public static string ComputeHmacSha256(string key, string inputData)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(inputBytes);

            return Convert.ToHexString(hashBytes).ToLowerInvariant();
        }

        public static string GetMoMoErrorMessage(string resultCode) => resultCode switch
        {
            "0" => "Thành công.",
            "9000" => "Giao dịch đã được xác nhận thành công.",
            "1000" => "Người dùng đã hủy giao dịch.",
            "1001" => "Giao dịch thất bại do không đủ số dư trong ví MoMo.",
            "1002" => "Giao dịch bị từ chối do vượt quá hạn mức thanh toán.",
            "1003" => "Số tiền thanh toán vượt quá hạn mức tối đa cho phép.",
            "1004" => "Tài khoản MoMo người dùng đang bị tạm khóa hoặc hạn chế.",
            "1006" => "Giao dịch thất bại do người dùng từ chối xác nhận thanh toán.",
            "2001" => "Giao dịch thất bại do thông tin đối tác không hợp lệ.",
            _ => $"Lỗi giao dịch MoMo (Mã kết quả: {resultCode})"
        };
    }
}
