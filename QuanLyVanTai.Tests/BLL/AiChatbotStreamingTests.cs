using System.Net;
using System.Text;
using System.Text.Json;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class AiChatbotStreamingTests
    {
        private sealed class FakeSseHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _responder;
            public string? LastRequestBody { get; private set; }
            public Uri? LastRequestUri { get; private set; }

            public FakeSseHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
            {
                _responder = responder;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                LastRequestUri = request.RequestUri;
                if (request.Content != null)
                {
                    LastRequestBody = await request.Content.ReadAsStringAsync(cancellationToken);
                }
                return await _responder(request, cancellationToken);
            }
        }

        private sealed class ChunkedSseStream : Stream
        {
            private readonly Func<int, CancellationToken, Task<byte[]?>> _nextChunk;
            private int _step;
            private byte[]? _current;
            private int _offset;

            public ChunkedSseStream(Func<int, CancellationToken, Task<byte[]?>> nextChunk)
            {
                _nextChunk = nextChunk;
            }

            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override bool CanWrite => false;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() { }
            public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

            public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            {
                while (_current == null || _offset >= _current.Length)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    _current = await _nextChunk(_step++, cancellationToken);
                    _offset = 0;
                    if (_current == null)
                        return 0;
                }

                int copyLen = Math.Min(buffer.Length, _current.Length - _offset);
                _current.AsSpan(_offset, copyLen).CopyTo(buffer.Span);
                _offset += copyLen;
                return copyLen;
            }
        }

        [Fact]
        public async Task Stream_GeminiMultiChunk_YieldsChunksInOrderAndUsesHistory()
        {
            string sseBody = string.Join("\n", new[]
            {
                ": keepalive",
                "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Xin chào \"}]}}]}",
                "",
                "data: ",
                "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"quý khách!\"}]}}]}",
                "data: [DONE]",
                ""
            });

            var handler = new FakeSseHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(sseBody, Encoding.UTF8, "text/event-stream")
                }));

            using var client = new HttpClient(handler);
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "Gemini",
                ApiKey = "test-gemini-key",
                Model = "gemini-1.5-flash"
            }, client);

            var history = new List<ChatMessageDto>
            {
                new() { Role = "user", Content = "Chào bạn" },
                new() { Role = "model", Content = "Chào bạn, tôi có thể giúp gì?" }
            };

            var chunks = new List<string>();
            await foreach (var chunk in service.SendMessageStreamAsync("Giá vé HN-HP?", history, "TUYẾN XE: HN-HP 120.000đ"))
            {
                chunks.Add(chunk);
            }

            Assert.Equal(new[] { "Xin chào ", "quý khách!" }, chunks);
            Assert.False(service.LastResponseUsedFallback);
            Assert.Contains("streamGenerateContent", handler.LastRequestUri!.ToString());
            Assert.Contains("alt=sse", handler.LastRequestUri!.ToString());

            using var bodyDoc = JsonDocument.Parse(handler.LastRequestBody!);
            var root = bodyDoc.RootElement;
            string systemText = root.GetProperty("systemInstruction").GetProperty("parts")[0].GetProperty("text").GetString()!;
            Assert.Contains("TUYẾN XE: HN-HP 120.000đ", systemText);

            var contents = root.GetProperty("contents");
            Assert.Equal(3, contents.GetArrayLength());
            Assert.Equal("Chào bạn, tôi có thể giúp gì?", contents[1].GetProperty("parts")[0].GetProperty("text").GetString());
            Assert.Equal("model", contents[1].GetProperty("role").GetString());
            Assert.Equal("Giá vé HN-HP?", contents[2].GetProperty("parts")[0].GetProperty("text").GetString());
        }

        [Fact]
        public async Task Stream_OpenAiMultiChunk_HandlesEmptyAndMalformedChunksAndDone()
        {
            string sseBody = string.Join("\n", new[]
            {
                "data: {\"choices\":[{\"delta\":{\"role\":\"assistant\"}}]}",
                "data: {\"choices\":[{\"delta\":{\"content\":\"Tuyến \"}}]}",
                "data: {malformed-json-line",
                "data: {\"choices\":[{\"delta\":{\"content\":\"Hà Nội - Đà Nẵng\"}}]}",
                "data: {\"choices\":[{\"delta\":{}}]}",
                "data: [DONE]",
                "data: {\"choices\":[{\"delta\":{\"content\":\"should-not-emit\"}}]}"
            });

            var handler = new FakeSseHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(sseBody, Encoding.UTF8, "text/event-stream")
                }));

            using var client = new HttpClient(handler);
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "OpenAI",
                ApiKey = "test-openai-key",
                Model = "gpt-4o-mini"
            }, client);

            var chunks = new List<string>();
            await foreach (var chunk in service.SendMessageStreamAsync("Tuyến nào?"))
            {
                chunks.Add(chunk);
            }

            Assert.Equal(new[] { "Tuyến ", "Hà Nội - Đà Nẵng" }, chunks);
            Assert.False(service.LastResponseUsedFallback);

            using var bodyDoc = JsonDocument.Parse(handler.LastRequestBody!);
            Assert.True(bodyDoc.RootElement.GetProperty("stream").GetBoolean());
        }

        [Fact]
        public async Task Stream_MidStreamIoException_ThrowsAfterEmittingInitialChunks()
        {
            var stream = new ChunkedSseStream((step, _) =>
            {
                if (step == 0)
                {
                    return Task.FromResult<byte[]?>(Encoding.UTF8.GetBytes(
                        "data: {\"choices\":[{\"delta\":{\"content\":\"Đoạn 1 \"}}]}\n"));
                }
                throw new IOException("Simulated connection reset mid-stream");
            });

            var handler = new FakeSseHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(stream)
                }));

            using var client = new HttpClient(handler);
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "OpenAI",
                ApiKey = "test-openai-key"
            }, client);

            var received = new List<string>();
            await Assert.ThrowsAsync<IOException>(async () =>
            {
                await foreach (var chunk in service.SendMessageStreamAsync("Xin hỏi"))
                {
                    received.Add(chunk);
                }
            });

            Assert.Equal(new[] { "Đoạn 1 " }, received);
        }

        [Fact]
        public async Task Stream_CancellationToken_StopsImmediately()
        {
            using var cts = new CancellationTokenSource();
            var stream = new ChunkedSseStream(async (step, ct) =>
            {
                if (step == 0)
                {
                    return Encoding.UTF8.GetBytes(
                        "data: {\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Phần đầu \"}]}}]}\n");
                }
                await Task.Delay(TimeSpan.FromSeconds(5), ct);
                return null;
            });

            var handler = new FakeSseHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(stream)
                }));

            using var client = new HttpClient(handler);
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "Gemini",
                ApiKey = "test-gemini-key"
            }, client);

            var received = new List<string>();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (var chunk in service.SendMessageStreamAsync("Xin hỏi", cancellationToken: cts.Token))
                {
                    received.Add(chunk);
                    cts.Cancel();
                }
            });

            Assert.Single(received);
            Assert.Equal("Phần đầu ", received[0]);
        }

        [Fact]
        public async Task Stream_OfflineOrMissingApiKey_YieldsFallbackResponse()
        {
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "Gemini",
                ApiKey = "YOUR_GEMINI_API_KEY_HERE"
            });

            var chunks = new List<string>();
            await foreach (var chunk in service.SendMessageStreamAsync("Giá vé bao nhiêu?", contextInfo: "TUYẾN XE: HN-HP 120.000đ"))
            {
                chunks.Add(chunk);
            }

            string combined = string.Concat(chunks);
            Assert.True(service.LastResponseUsedFallback);
            Assert.True(chunks.Count >= 1);
            Assert.Contains("TUYẾN XE: HN-HP 120.000đ", combined);
        }

        [Fact]
        public async Task Stream_HttpErrorBeforeFirstChunk_FallsBackOfflineGracefully()
        {
            var handler = new FakeSseHandler((_, _) =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = new StringContent("{\"error\":\"unavailable\"}")
                }));

            using var client = new HttpClient(handler);
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "Gemini",
                ApiKey = "test-key"
            }, client);

            var chunks = new List<string>();
            await foreach (var chunk in service.SendMessageStreamAsync("Lịch trình chạy xe?"))
            {
                chunks.Add(chunk);
            }

            string combined = string.Concat(chunks);
            Assert.True(service.LastResponseUsedFallback);
            Assert.Contains("Xe xuất bến hàng ngày", combined);
        }

        private const string SampleCatalog =
            "[DATA] Nhà xe VanTai Express\n" +
            "[ROUTE] Hà Nội - Đà Nẵng|760|14.5|380000\n" +
            "[ROUTE] TP. Hồ Chí Minh - Vũng Tàu|95|2|150000\n";

        [Fact]
        public async Task Stream_OfflineUnknownDestination_RepliesNoRouteInsteadOfGenericFallback()
        {
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "Gemini",
                ApiKey = "offline"
            });

            var chunks = new List<string>();
            await foreach (var chunk in service.SendMessageStreamAsync("tôi muốn đi bình định", contextInfo: SampleCatalog))
            {
                chunks.Add(chunk);
            }

            string combined = string.Concat(chunks);
            Assert.True(service.LastResponseUsedFallback);
            Assert.Contains("chưa khai thác tuyến đến **Bình Định**", combined);
            Assert.Contains("Hà Nội – Đà Nẵng", combined);
        }

        [Fact]
        public async Task Stream_OfflineOffTopicQuestion_RepliesOutOfScopeWithoutRouteDump()
        {
            var service = new AiChatbotService(new AiChatbotConfig
            {
                Provider = "Gemini",
                ApiKey = "offline"
            });

            var chunks = new List<string>();
            await foreach (var chunk in service.SendMessageStreamAsync("Khi nào trời mưa", contextInfo: SampleCatalog))
            {
                chunks.Add(chunk);
            }

            string combined = string.Concat(chunks);
            Assert.Contains("ngoài phạm vi hỗ trợ", combined);
            Assert.DoesNotContain("Hà Nội – Đà Nẵng", combined);
        }
    }
}
