using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Core.Logging;
using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Dịch vụ AI Chatbot hỗ trợ khách hàng - gọi Gemini API và OpenAI API bất đồng bộ (hỗ trợ cả streaming SSE).
    /// Tự động fallback về câu trả lời nội bộ nếu API không khả dụng.
    /// </summary>
    public class AiChatbotService : IAiChatbotService
    {
        private static readonly HttpClient DefaultHttpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private readonly HttpClient _httpClient;
        private readonly AiChatbotConfig _config;
        private readonly TimeSpan _streamTimeout;

        public string CurrentProvider => _config.Provider;
        public bool LastResponseUsedFallback { get; private set; }

        public AiChatbotService(AiChatbotConfig config)
            : this(config, null, null)
        {
        }

        public AiChatbotService(AiChatbotConfig config, HttpClient? httpClient, TimeSpan? streamTimeout = null)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _httpClient = httpClient ?? DefaultHttpClient;
            _streamTimeout = streamTimeout ?? TimeSpan.FromSeconds(30);
        }

        private static bool IsApiKeyUnconfigured(string? apiKey)
        {
            return string.IsNullOrWhiteSpace(apiKey) ||
                   apiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(apiKey.Trim(), "offline", StringComparison.OrdinalIgnoreCase);
        }

        // ====================================================================================
        // HÀM CHÍNH: Gửi tin nhắn và nhận phản hồi
        // ====================================================================================
        public async Task<AiChatbotResponse> SendMessageAsync(
            string userMessage,
            List<ChatMessageDto>? conversationHistory = null,
            string? contextInfo = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                return new AiChatbotResponse { Success = false, ErrorMessage = "Tin nhắn không được để trống." };

            if (IsApiKeyUnconfigured(_config.ApiKey))
            {
                LoggerService.Warning("AI Chatbot: API Key chưa được cấu hình. Sử dụng chế độ demo ngoại tuyến.");
                LastResponseUsedFallback = true;
                return GetOfflineFallbackResponse(userMessage, null, contextInfo);
            }

            try
            {
                var response = _config.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase)
                    ? await CallOpenAiAsync(userMessage, conversationHistory, contextInfo, cancellationToken)
                    : await CallGeminiAsync(userMessage, conversationHistory, contextInfo, cancellationToken);

                LastResponseUsedFallback = response.IsFallback;
                return response;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (TaskCanceledException)
            {
                LoggerService.Warning("AI Chatbot: Request bị hủy do timeout sau 30 giây.");
                LastResponseUsedFallback = true;
                return new AiChatbotResponse
                {
                    Success = false,
                    IsFallback = true,
                    ErrorMessage = "Yêu cầu tới AI bị quá thời gian (timeout). Vui lòng thử lại.",
                    ResponseText = "Xin lỗi, hệ thống AI đang bận. Vui lòng thử lại sau giây lát hoặc liên hệ nhân viên để được hỗ trợ."
                };
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "AI Chatbot: Lỗi khi gọi {Provider} API.", _config.Provider);
                LastResponseUsedFallback = true;
                return GetOfflineFallbackResponse(userMessage, ex.Message, contextInfo);
            }
        }

        // ====================================================================================
        // HÀM STREAMING: Trả phản hồi dần từng đoạn qua SSE
        // ====================================================================================
        public async IAsyncEnumerable<string> SendMessageStreamAsync(
            string userMessage,
            List<ChatMessageDto>? conversationHistory = null,
            string? contextInfo = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
                yield break;

            if (IsApiKeyUnconfigured(_config.ApiKey))
            {
                LoggerService.Warning("AI Chatbot (Stream): API Key chưa được cấu hình. Sử dụng chế độ demo ngoại tuyến.");
                LastResponseUsedFallback = true;
                var fallback = GetOfflineFallbackResponse(userMessage, null, contextInfo);
                foreach (var chunk in SplitIntoStreamChunks(fallback.ResponseText))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    yield return chunk;
                }
                yield break;
            }

            LastResponseUsedFallback = false;
            bool isOpenAi = _config.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase);
            bool emittedAnyChunk = false;

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            if (_streamTimeout > TimeSpan.Zero && _streamTimeout != Timeout.InfiniteTimeSpan)
            {
                timeoutCts.CancelAfter(_streamTimeout);
            }

            HttpResponseMessage? response = null;
            AiChatbotResponse? fallbackBeforeStream = null;

            try
            {
                using var request = isOpenAi
                    ? BuildOpenAiRequest(userMessage, conversationHistory, contextInfo, stream: true)
                    : BuildGeminiRequest(userMessage, conversationHistory, contextInfo, stream: true);

                response = await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    timeoutCts.Token).ConfigureAwait(false);

                if (!response.IsSuccessStatusCode)
                {
                    string errorBody = await response.Content.ReadAsStringAsync(timeoutCts.Token).ConfigureAwait(false);
                    LoggerService.Warning("{Provider} Stream API trả về lỗi HTTP {StatusCode}: {Body}",
                        _config.Provider, (int)response.StatusCode, errorBody);
                    LastResponseUsedFallback = true;
                    fallbackBeforeStream = GetOfflineFallbackResponse(userMessage, $"Lỗi HTTP {(int)response.StatusCode}", contextInfo);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                response?.Dispose();
                throw;
            }
            catch (OperationCanceledException ex)
            {
                response?.Dispose();
                LoggerService.Warning("AI Chatbot (Stream): Quá thời gian chờ khi kết nối tới {Provider}.", _config.Provider);
                throw new TimeoutException("Yêu cầu tới AI bị quá thời gian (timeout).", ex);
            }
            catch (Exception ex)
            {
                response?.Dispose();
                LoggerService.Error(ex, "AI Chatbot (Stream): Lỗi kết nối tới {Provider} API.", _config.Provider);
                LastResponseUsedFallback = true;
                fallbackBeforeStream = GetOfflineFallbackResponse(userMessage, ex.Message, contextInfo);
            }

            if (fallbackBeforeStream != null)
            {
                response?.Dispose();
                foreach (var chunk in SplitIntoStreamChunks(fallbackBeforeStream.ResponseText))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    yield return chunk;
                }
                yield break;
            }

            using (response)
            {
                await using var stream = await response!.Content.ReadAsStreamAsync(timeoutCts.Token).ConfigureAwait(false);
                using var reader = new StreamReader(stream, Encoding.UTF8);

                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string? line;
                    try
                    {
                        line = await reader.ReadLineAsync(timeoutCts.Token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (OperationCanceledException ex)
                    {
                        LoggerService.Warning("AI Chatbot (Stream): Quá thời gian đọc luồng SSE.");
                        throw new TimeoutException("Luồng phản hồi AI bị quá thời gian (timeout).", ex);
                    }
                    catch (Exception ex)
                    {
                        LoggerService.Error(ex, "AI Chatbot (Stream): Lỗi đọc luồng SSE từ {Provider}.", _config.Provider);
                        if (emittedAnyChunk)
                        {
                            throw new IOException($"Luồng phản hồi AI bị gián đoạn: {ex.Message}", ex);
                        }

                        LastResponseUsedFallback = true;
                        fallbackBeforeStream = GetOfflineFallbackResponse(userMessage, ex.Message, contextInfo);
                        break;
                    }

                    if (line == null)
                        break;

                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith(':'))
                        continue;

                    if (!line.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string dataPayload = line.Substring(5).Trim();
                    if (string.IsNullOrEmpty(dataPayload))
                        continue;

                    if (string.Equals(dataPayload, "[DONE]", StringComparison.OrdinalIgnoreCase))
                        break;

                    if (TryExtractSseText(dataPayload, isOpenAi, out string chunkText, out string? streamError, out bool malformed))
                    {
                        if (!string.IsNullOrEmpty(streamError))
                        {
                            LoggerService.Warning("AI Chatbot (Stream): Nhận được thông báo lỗi trong SSE: {Error}", streamError);
                            if (emittedAnyChunk)
                            {
                                throw new InvalidOperationException($"AI API báo lỗi giữa luồng: {streamError}");
                            }

                            LastResponseUsedFallback = true;
                            fallbackBeforeStream = GetOfflineFallbackResponse(userMessage, streamError, contextInfo);
                            break;
                        }

                        if (!string.IsNullOrEmpty(chunkText))
                        {
                            emittedAnyChunk = true;
                            yield return chunkText;
                        }
                    }
                    else if (malformed)
                    {
                        LoggerService.Warning("AI Chatbot (Stream): Bỏ qua SSE chunk JSON không hợp lệ: {Payload}", dataPayload);
                    }
                }
            }

            if (fallbackBeforeStream != null)
            {
                foreach (var chunk in SplitIntoStreamChunks(fallbackBeforeStream.ResponseText))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    yield return chunk;
                }
                yield break;
            }

            if (!emittedAnyChunk)
            {
                LastResponseUsedFallback = true;
                var emptyFallback = GetOfflineFallbackResponse(userMessage, "Không nhận được nội dung từ luồng AI.", contextInfo);
                foreach (var chunk in SplitIntoStreamChunks(emptyFallback.ResponseText))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    yield return chunk;
                }
            }
            else
            {
                LoggerService.Info("AI Chatbot [{Provider}]: Streaming hoàn tất.", _config.Provider);
            }
        }

        internal static bool TryExtractSseText(
            string jsonPayload,
            bool isOpenAi,
            out string text,
            out string? errorMessage,
            out bool malformed)
        {
            text = string.Empty;
            errorMessage = null;
            malformed = false;

            try
            {
                using var doc = JsonDocument.Parse(jsonPayload);
                var root = doc.RootElement;

                if (root.ValueKind != JsonValueKind.Object)
                    return false;

                if (root.TryGetProperty("error", out var errorEl))
                {
                    if (errorEl.ValueKind == JsonValueKind.Object &&
                        errorEl.TryGetProperty("message", out var msgEl))
                    {
                        errorMessage = msgEl.GetString() ?? "Lỗi không xác định từ AI API.";
                    }
                    else
                    {
                        errorMessage = errorEl.ToString();
                    }
                    return true;
                }

                if (isOpenAi)
                {
                    if (root.TryGetProperty("choices", out var choices) &&
                        choices.ValueKind == JsonValueKind.Array &&
                        choices.GetArrayLength() > 0)
                    {
                        var firstChoice = choices[0];
                        if (firstChoice.TryGetProperty("delta", out var delta) &&
                            delta.ValueKind == JsonValueKind.Object &&
                            delta.TryGetProperty("content", out var contentEl) &&
                            contentEl.ValueKind == JsonValueKind.String)
                        {
                            text = contentEl.GetString() ?? string.Empty;
                            return true;
                        }

                        if (firstChoice.TryGetProperty("message", out var msgObj) &&
                            msgObj.ValueKind == JsonValueKind.Object &&
                            msgObj.TryGetProperty("content", out var msgContentEl) &&
                            msgContentEl.ValueKind == JsonValueKind.String)
                        {
                            text = msgContentEl.GetString() ?? string.Empty;
                            return true;
                        }
                    }

                    return false;
                }

                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.ValueKind == JsonValueKind.Array &&
                    candidates.GetArrayLength() > 0)
                {
                    var firstCandidate = candidates[0];
                    if (firstCandidate.TryGetProperty("content", out var contentPart) &&
                        contentPart.ValueKind == JsonValueKind.Object &&
                        contentPart.TryGetProperty("parts", out var parts) &&
                        parts.ValueKind == JsonValueKind.Array &&
                        parts.GetArrayLength() > 0)
                    {
                        var sb = new StringBuilder();
                        foreach (var part in parts.EnumerateArray())
                        {
                            if (part.TryGetProperty("text", out var textEl) &&
                                textEl.ValueKind == JsonValueKind.String)
                            {
                                sb.Append(textEl.GetString());
                            }
                        }

                        text = sb.ToString();
                        return true;
                    }
                }

                return false;
            }
            catch (JsonException)
            {
                malformed = true;
                return false;
            }
        }

        private static IEnumerable<string> SplitIntoStreamChunks(string text)
        {
            if (string.IsNullOrEmpty(text))
                yield break;

            // Tách theo dòng để fallback cũng hiển thị mượt mà dần theo từng đoạn
            int index = 0;
            while (index < text.Length)
            {
                int nextNewLine = text.IndexOf('\n', index);
                if (nextNewLine < 0)
                {
                    yield return text[index..];
                    yield break;
                }

                int end = nextNewLine + 1;
                yield return text[index..end];
                index = end;
            }
        }

        // ====================================================================================
        // GEMINI API (Google AI Studio)
        // Endpoint: https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent
        // Streaming: ...:streamGenerateContent?alt=sse
        // ====================================================================================
        private HttpRequestMessage BuildGeminiRequest(
            string userMessage,
            List<ChatMessageDto>? history,
            string? contextInfo,
            bool stream)
        {
            string model = string.IsNullOrWhiteSpace(_config.Model) ? "gemini-3.5-flash-lite" : _config.Model;
            string endpoint;

            if (!string.IsNullOrWhiteSpace(_config.CustomApiUrl))
            {
                endpoint = _config.CustomApiUrl;
                if (stream && !endpoint.Contains("alt=sse", StringComparison.OrdinalIgnoreCase))
                {
                    endpoint += endpoint.Contains('?') ? "&alt=sse" : "?alt=sse";
                }
            }
            else
            {
                string action = stream ? "streamGenerateContent?alt=sse&" : "generateContent?";
                endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:{action}key={_config.ApiKey}";
            }

            // Xây dựng danh sách turn (contents) - bỏ qua system role vì Gemini dùng systemInstruction
            var contents = new List<object>();

            if (history != null)
            {
                foreach (var msg in history)
                {
                    if (msg.Role == "system") continue;
                    string geminiRole = (string.Equals(msg.Role, "assistant", StringComparison.OrdinalIgnoreCase) ||
                                         string.Equals(msg.Role, "model", StringComparison.OrdinalIgnoreCase))
                        ? "model"
                        : "user";
                    contents.Add(new { role = geminiRole, parts = new[] { new { text = msg.Content } } });
                }
            }

            contents.Add(new { role = "user", parts = new[] { new { text = userMessage } } });

            string systemPrompt = BuildSystemPrompt(contextInfo);

            var requestBody = new
            {
                systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
                contents = contents,
                generationConfig = new
                {
                    temperature = _config.Temperature,
                    maxOutputTokens = _config.MaxTokens,
                    topP = 0.9
                },
                safetySettings = new[]
                {
                    new { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_ONLY_HIGH" },
                    new { category = "HARM_CATEGORY_HATE_SPEECH", threshold = "BLOCK_ONLY_HIGH" }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            return new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }

        private async Task<AiChatbotResponse> CallGeminiAsync(
            string userMessage,
            List<ChatMessageDto>? history,
            string? contextInfo,
            CancellationToken ct)
        {
            using var request = BuildGeminiRequest(userMessage, history, contextInfo, stream: false);
            var response = await _httpClient.SendAsync(request, ct);
            var responseBody = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                LoggerService.Warning("Gemini API trả về lỗi HTTP {StatusCode}: {Body}", (int)response.StatusCode, responseBody);
                return GetOfflineFallbackResponse(userMessage, $"Lỗi HTTP {(int)response.StatusCode}", contextInfo);
            }

            // Parse phản hồi JSON của Gemini
            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;

            if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var firstCandidate = candidates[0];
                if (firstCandidate.TryGetProperty("content", out var contentPart) &&
                    contentPart.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0)
                {
                    string text = parts[0].GetProperty("text").GetString() ?? "";
                    LoggerService.Info("AI Chatbot [Gemini]: Phản hồi thành công ({Length} ký tự).", text.Length);
                    return new AiChatbotResponse { Success = true, ResponseText = text.Trim(), ProviderUsed = "Gemini" };
                }
            }

            return GetOfflineFallbackResponse(userMessage, "Không parse được phản hồi từ Gemini.", contextInfo);
        }

        // ====================================================================================
        // OPENAI API (gpt-4o-mini, gpt-3.5-turbo...)
        // Endpoint: https://api.openai.com/v1/chat/completions
        // ====================================================================================
        private HttpRequestMessage BuildOpenAiRequest(
            string userMessage,
            List<ChatMessageDto>? history,
            string? contextInfo,
            bool stream)
        {
            string endpoint = !string.IsNullOrWhiteSpace(_config.CustomApiUrl)
                ? _config.CustomApiUrl
                : "https://api.openai.com/v1/chat/completions";

            string model = string.IsNullOrWhiteSpace(_config.Model) ? "gpt-4o-mini" : _config.Model;

            var messages = new List<object>
            {
                new { role = "system", content = BuildSystemPrompt(contextInfo) }
            };

            if (history != null)
            {
                foreach (var msg in history.Where(m => m.Role != "system"))
                {
                    string openAiRole = msg.Role == "model" ? "assistant" : msg.Role;
                    messages.Add(new { role = openAiRole, content = msg.Content });
                }
            }

            messages.Add(new { role = "user", content = userMessage });

            var requestBody = new
            {
                model = model,
                messages = messages,
                temperature = _config.Temperature,
                max_tokens = _config.MaxTokens,
                stream = stream
            };

            var json = JsonSerializer.Serialize(requestBody);
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _config.ApiKey);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return request;
        }

        private async Task<AiChatbotResponse> CallOpenAiAsync(
            string userMessage,
            List<ChatMessageDto>? history,
            string? contextInfo,
            CancellationToken ct)
        {
            using var request = BuildOpenAiRequest(userMessage, history, contextInfo, stream: false);
            var response = await _httpClient.SendAsync(request, ct);
            var responseBody = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                LoggerService.Warning("OpenAI API trả về lỗi HTTP {StatusCode}: {Body}", (int)response.StatusCode, responseBody);
                return GetOfflineFallbackResponse(userMessage, $"Lỗi HTTP {(int)response.StatusCode}", contextInfo);
            }

            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;

            if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
            {
                var firstChoice = choices[0];
                if (firstChoice.TryGetProperty("message", out var message) &&
                    message.TryGetProperty("content", out var contentEl))
                {
                    string text = contentEl.GetString() ?? "";
                    LoggerService.Info("AI Chatbot [OpenAI]: Phản hồi thành công ({Length} ký tự).", text.Length);
                    return new AiChatbotResponse { Success = true, ResponseText = text.Trim(), ProviderUsed = "OpenAI" };
                }
            }

            return GetOfflineFallbackResponse(userMessage, "Không parse được phản hồi từ OpenAI.", contextInfo);
        }

        // ====================================================================================
        // SYSTEM PROMPT định hướng vai trò Chatbot là nhân viên tư vấn nhà xe
        // ====================================================================================
        public string BuildSystemPrompt(string? extraContext = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Bạn là một nhân viên tư vấn thân thiện, chuyên nghiệp của nhà xe VanTai Express.");
            sb.AppendLine("Nhiệm vụ của bạn là tư vấn và hỗ trợ khách hàng về:");
            sb.AppendLine("1. Lịch trình chạy xe: Giờ xuất phát, hành trình, thời gian di chuyển ước tính");
            sb.AppendLine("2. Giá vé: Giá cước, phụ thu, ưu đãi (nếu có)");
            sb.AppendLine("3. Thông tin tuyến đường: Điểm đón, trả khách, các trạm trung chuyển");
            sb.AppendLine("4. Loại xe: giường nằm 22 chỗ + WC, giường nằm 24 chỗ, giường nằm 32 chỗ + WC, giường nằm 34 chỗ");
            sb.AppendLine("5. Hướng dẫn đặt vé, thanh toán, hoàn/đổi vé");
            sb.AppendLine("6. Thông tin liên hệ hỗ trợ: Hotline, địa chỉ văn phòng");
            sb.AppendLine();
            sb.AppendLine("Quy tắc trả lời:");
            sb.AppendLine("- Luôn dùng tiếng Việt, thân thiện, lịch sự");
            sb.AppendLine("- Ưu tiên trả lời ngắn gọn, đúng trọng tâm câu hỏi");
            sb.AppendLine("- Nếu không có thông tin cụ thể, hướng khách gọi Hotline: 1900 1234");
            sb.AppendLine("- Không tự bịa thông tin giá vé/lịch trình nếu không chắc chắn");
            sb.AppendLine("- Kết thúc mỗi câu trả lời bằng câu hỏi mở để giữ cuộc trò chuyện");

            if (!string.IsNullOrWhiteSpace(extraContext))
            {
                sb.AppendLine();
                sb.AppendLine("=== THÔNG TIN HỆ THỐNG THỰC TẾ CỦA NHÀ XE (dùng để tư vấn) ===");
                sb.AppendLine(extraContext);
            }

            return sb.ToString();
        }

        // ====================================================================================
        // TEST KẾT NỐI
        // ====================================================================================
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var result = await SendMessageAsync("Xin chào, bạn có thể giúp tôi không?");
                return result.Success;
            }
            catch
            {
                return false;
            }
        }

        // ====================================================================================
        // FALLBACK nội bộ khi API không khả dụng (không cần internet)
        // ====================================================================================
        private static AiChatbotResponse GetOfflineFallbackResponse(string userMessage, string? errorDetails = null, string? contextInfo = null)
        {
            var catalog = OfflineCatalog.TryParse(contextInfo);
            if (catalog != null)
            {
                return new AiChatbotResponse
                {
                    Success = true,
                    ResponseText = BuildOfflineReply(userMessage, catalog),
                    ProviderUsed = "Offline-Fallback",
                    IsFallback = true
                };
            }

            string text = userMessage.ToLower();
            string reply;

            if (text.Contains("giá vé") || text.Contains("giá") || text.Contains("bao nhiêu tiền"))
            {
                if (!string.IsNullOrWhiteSpace(contextInfo) && contextInfo.Contains("TUYẾN XE"))
                {
                    reply = "💰 Bảng giá vé các tuyến đang khai thác:\n" +
                            contextInfo.Trim() + "\n\n" +
                            "Giá vé đã bao gồm bảo hiểm hành khách và nước uống. Bạn muốn đặt vé cho tuyến nào ạ?";
                }
                else
                {
                    reply = "💰 Giá vé tham khảo của nhà xe:\n" +
                            "• Tuyến Hà Nội - Đà Nẵng: từ 380.000đ\n" +
                            "• Tuyến Hà Nội - TP. HCM: từ 750.000đ\n" +
                            "• Tuyến TP. HCM - Đà Lạt: từ 280.000đ\n" +
                            "• Tuyến Hà Nội - Hải Phòng: từ 120.000đ\n" +
                            "• Tuyến TP. HCM - Vũng Tàu: từ 150.000đ\n\n" +
                            "Giá có thể thay đổi theo hạng ghế/giường nằm. Bạn muốn đi tuyến nào và thời gian nào ạ?";
                }
            }
            else if (text.Contains("lịch") || text.Contains("giờ") || text.Contains("mấy giờ") || text.Contains("khởi hành"))
            {
                reply = "🕐 Xe xuất bến hàng ngày theo các khung giờ:\n" +
                        "• Sáng sớm: 5:00 - 7:00\n" +
                        "• Buổi sáng: 8:00 - 10:00\n" +
                        "• Buổi chiều: 13:00 - 15:00\n" +
                        "• Tối & đêm: 18:00 - 22:00\n\n" +
                        "Lịch cụ thể theo tuyến, bạn muốn hỏi tuyến nào ạ?";
            }
            else if (text.Contains("đặt vé") || text.Contains("mua vé") || text.Contains("booking"))
            {
                reply = "🎫 Để đặt vé, bạn có thể:\n" +
                        "1. Gọi Hotline: **1900 1234** (miễn phí 8:00-22:00)\n" +
                        "2. Đến trực tiếp văn phòng nhà xe\n" +
                        "3. Nhờ nhân viên tại đây hỗ trợ đặt vé\n\n" +
                        "Bạn muốn đặt vé tuyến nào và ngày nào ạ?";
            }
            else if (text.Contains("hoàn") || text.Contains("đổi") || text.Contains("trả vé") || text.Contains("hủy"))
            {
                reply = "🔄 Chính sách đổi/hoàn vé:\n" +
                        "• Trước 24h: Hoàn 80% giá vé\n" +
                        "• Trước 12h: Hoàn 50% giá vé\n" +
                        "• Dưới 12h: Không hoàn tiền\n\n" +
                        "Để đổi/hoàn vé, vui lòng liên hệ Hotline: 1900 1234. Bạn cần hỗ trợ thêm gì không ạ?";
            }
            else if (text.Contains("điểm đón") || text.Contains("trạm") || text.Contains("bến xe") || text.Contains("lên xe"))
            {
                reply = "📍 Các điểm đón/trả khách chính:\n" +
                        "• **Hà Nội**: Bến xe Mỹ Đình, Bến xe Giáp Bát\n" +
                        "• **TP. HCM**: Bến xe Miền Đông mới (TP. Thủ Đức)\n" +
                        "• **Đà Nẵng**: Bến xe Trung tâm Đà Nẵng\n" +
                        "• **Đà Lạt**: Bến xe Liên tỉnh Đà Lạt\n\n" +
                        "Bạn cần thông tin điểm đón cho tuyến cụ thể nào ạ?";
            }
            else if (text.Contains("loại xe") || text.Contains("ghế") || text.Contains("giường") || text.Contains("wc"))
            {
                reply = "🚌 Các loại xe phục vụ:\n" +
                        "• **Giường nằm 22 chỗ + WC**: 2 tầng, 11 giường mỗi tầng, có WC trên xe\n" +
                        "• **Giường nằm 24 chỗ**: 2 tầng, 12 cabin VIP mỗi tầng\n" +
                        "• **Giường nằm 32 chỗ + WC**: 2 tầng, 16 giường mỗi tầng, có WC trên xe\n" +
                        "• **Giường nằm 34 chỗ**: 2 tầng, 17 giường mỗi tầng\n\n" +
                        "Bạn ưu tiên loại xe nào cho chuyến đi ạ?";
            }
            else if (text.Contains("xin chào") || text.Contains("hello") || text.Contains("hi") || text.Contains("chào"))
            {
                reply = "👋 Xin chào! Tôi là trợ lý ảo của nhà xe **VanTai Express**.\n\n" +
                        "Tôi có thể giúp bạn tư vấn về:\n" +
                        "🎫 Giá vé & đặt vé\n" +
                        "🕐 Lịch trình xe chạy\n" +
                        "📍 Điểm đón/trả khách\n" +
                        "🚌 Các loại xe\n\n" +
                        "Bạn cần hỗ trợ gì ạ?";
            }
            else
            {
                reply = "🤝 Cảm ơn bạn đã liên hệ nhà xe **VanTai Express**!\n\n" +
                        "Hiện tại hệ thống AI đang bảo trì tạm thời. Để được hỗ trợ nhanh nhất, vui lòng:\n" +
                        "📞 Gọi Hotline: **1900 1234** (miễn phí, 8:00-22:00)\n" +
                        "💬 Nhắn tin Fanpage: **facebook.com/VanTaiExpress**\n\n" +
                        "Bạn có câu hỏi nào khác không ạ?";
            }

            return new AiChatbotResponse
            {
                Success = true,
                ResponseText = reply,
                ProviderUsed = "Offline-Fallback",
                IsFallback = true
            };
        }

        // ====================================================================================
        // CHẾ ĐỘ NGOẠI TUYẾN THÔNG MINH: trả lời dựa trên dữ liệu thật của hệ thống
        // Context do UI dựng theo dạng dòng có thẻ: [ROUTE] ...|...|...
        // ====================================================================================
        private sealed record OfflineRoute(string Name, string ShortName, string Km, string Hours, string Price, string[] Endpoints);
        private sealed record OfflineVehicle(string Type, string Seats);
        private sealed record OfflinePromo(string Code, string Name, string Value, string EndDate);
        private sealed record OfflineStation(string Name, string City);
        private sealed record OfflineSchedule(string Route, string Time, string Vehicle);

        private sealed class OfflineCatalog
        {
            public List<OfflineRoute> Routes { get; } = new();
            public Dictionary<string, List<string>> RouteVehicles { get; } = new(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, List<string>> RouteStations { get; } = new(StringComparer.OrdinalIgnoreCase);
            public List<OfflineVehicle> Vehicles { get; } = new();
            public List<OfflinePromo> Promos { get; } = new();
            public List<OfflineStation> Stations { get; } = new();
            public List<OfflineSchedule> Schedules { get; } = new();

            public static OfflineCatalog? TryParse(string? contextInfo)
            {
                if (string.IsNullOrWhiteSpace(contextInfo)) return null;
                var cat = new OfflineCatalog();
                foreach (string raw in contextInfo.Split('\n'))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] != '[') continue;
                    int close = line.IndexOf(']');
                    if (close <= 1) continue;
                    string tag = line[1..close].Trim().ToUpperInvariant();
                    string[] p = line[(close + 1)..].Trim().Split('|');
                    switch (tag)
                    {
                        case "ROUTE" when p.Length >= 4:
                            string name = p[0].Trim();
                            cat.Routes.Add(new OfflineRoute(name, ShortRouteName(name), p[1].Trim(), p[2].Trim(), p[3].Trim(), SplitEndpoints(name)));
                            break;
                        case "ROUTE_VEHICLE" when p.Length >= 2:
                            AddToList(cat.RouteVehicles, p[0].Trim(), p[1].Trim());
                            break;
                        case "ROUTE_STATION" when p.Length >= 2:
                            AddToList(cat.RouteStations, p[0].Trim(), p[1].Trim());
                            break;
                        case "VEHICLE" when p.Length >= 2:
                            cat.Vehicles.Add(new OfflineVehicle(p[0].Trim(), p[1].Trim()));
                            break;
                        case "PROMO" when p.Length >= 4:
                            cat.Promos.Add(new OfflinePromo(p[0].Trim(), p[1].Trim(), p[2].Trim(), p[3].Trim()));
                            break;
                        case "STATION" when p.Length >= 2:
                            cat.Stations.Add(new OfflineStation(p[0].Trim(), p[1].Trim()));
                            break;
                        case "SCHEDULE" when p.Length >= 3:
                            cat.Schedules.Add(new OfflineSchedule(p[0].Trim(), p[1].Trim(), p[2].Trim()));
                            break;
                    }
                }

                return cat.Routes.Count == 0 && cat.Vehicles.Count == 0 && cat.Stations.Count == 0 && cat.Schedules.Count == 0
                    ? null
                    : cat;
            }

            private static void AddToList(Dictionary<string, List<string>> map, string key, string value)
            {
                if (!map.TryGetValue(key, out var list))
                    map[key] = list = new List<string>();
                if (!list.Contains(value)) list.Add(value);
            }
        }

        private static string BuildOfflineReply(string userMessage, OfflineCatalog cat)
        {
            string q = NormalizeText(userMessage);
            bool Has(string key) => q.Contains(key);
            bool HasWord(string word) => Regex.IsMatch(q, $@"\b{Regex.Escape(word)}\b");

            var route = MatchRoute(q, cat);
            string shortRoute = route?.ShortName ?? string.Empty;

            bool isBooking = Has("dat ve") || Has("mua ve") || Has("booking") || Has("dat cho");
            bool isRefund = Has("hoan") || Has("doi ve") || Has("tra ve") || Has("huy ve") || HasWord("huy");
            bool isPromo = Has("khuyen mai") || Has("giam gia") || Has("uu dai") || Has("ma giam") || Has("voucher") || HasWord("ma");
            bool isSchedule = Has("lich") || Has("khoi hanh") || Has("chuyen") || Has("xuat ben") || HasWord("gio") || Has("may gio");
            bool isStation = Has("diem don") || Has("don khach") || Has("tra khach") || Has("ben xe") || Has("tram") || Has("diem tra") || Has("don o dau");
            bool isVehicle = Has("loai xe") || Has("giuong") || Has("limousine") || Has("ghe") || Has("tien ich") || Has("xe gi") || Has("dong xe");
            bool isFare = Has("gia") || Has("bao nhieu") || Has("cuoc") || Has("nhieu tien") || Has("bang gia") || HasWord("ve");
            bool isTravel = Regex.IsMatch(q, @"\b(muon di|muon den|muon toi|muon dat|co xe di|co chuyen di|di den|di toi|di dau|tuyen)\b")
                || Regex.IsMatch(q, @"\b(?:di|den|toi)\s+[a-z]");
            bool isGreeting = Regex.IsMatch(q, @"\b(xin chao|hello|hi|chao|alo)\b");

            if (isBooking) return BuildBookingReply(shortRoute);
            if (isRefund) return BuildRefundReply();
            if (isPromo) return BuildPromoReply(cat);

            if (route != null)
            {
                if (isSchedule) return BuildRouteScheduleReply(route, cat);
                if (isStation) return BuildRouteStationReply(route, cat);
                if (isVehicle) return BuildRouteVehicleReply(route, cat);
                return BuildRouteFareReply(route, cat);
            }

            if (isFare) return BuildFareListReply(cat);
            if (isSchedule) return BuildScheduleListReply(cat);
            if (isStation) return BuildStationListReply(cat);
            if (isVehicle) return BuildVehicleListReply(cat);
            if (isTravel) return BuildUnknownRouteReply(ExtractDestination(userMessage), cat);
            if (isGreeting) return BuildGreetingReply();

            return BuildGenericReply();
        }

        private static readonly HashSet<string> DestinationStopWords = new(StringComparer.Ordinal)
        {
            "khong", "ko", "a", "vay", "nhe", "the", "nhi", "nao", "bao", "gio", "khi",
            "ngay", "hom", "nay", "mai", "tuan", "thang", "duoc", "muon", "can"
        };

        private static string? ExtractDestination(string userMessage)
        {
            var match = Regex.Match(userMessage, @"(?:muốn|muon|mún)\s+(?:đi|di|đến|den|tới|toi)\s+([\p{L}][\p{L}\s]{1,40})", RegexOptions.IgnoreCase);
            if (!match.Success)
                match = Regex.Match(userMessage, @"\b(?:đi|di|đến|den|tới|toi|tuyến|tuyen)\s+([\p{L}][\p{L}\s]{1,40})", RegexOptions.IgnoreCase);
            if (!match.Success) return null;

            string raw = Regex.Replace(match.Groups[1].Value, @"[?.!,;:].*$", string.Empty).Trim();
            raw = Regex.Split(raw, @"\s+(?:vào|vao|ngày|ngay|trong|lúc|luc|khoảng|khoang|bằng|bang|với|voi)\s+", RegexOptions.IgnoreCase)[0].Trim();
            var tokens = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            while (tokens.Count > 0 && DestinationStopWords.Contains(NormalizeText(tokens[^1])))
                tokens.RemoveAt(tokens.Count - 1);
            if (tokens.Count == 0) return null;

            return CultureInfo.GetCultureInfo("vi-VN").TextInfo.ToTitleCase(string.Join(" ", tokens));
        }

        private static string BuildRouteFareReply(OfflineRoute route, OfflineCatalog cat)
        {
            var sb = new StringBuilder();
            sb.Append($"Tuyến **{route.ShortName}** ({FormatKm(route.Km)} km, ~{FormatHours(route.Hours)}) có giá niêm yết **{FormatPrice(route.Price)}đ/vé**");
            if (cat.RouteVehicles.TryGetValue(route.Name, out var vlist) && vlist.Count > 0)
                sb.Append($" — xe {string.Join(", ", vlist)}");
            sb.Append('.');
            var promo = PickPromo(cat.Promos);
            if (promo != null)
                sb.Append($" Đặt hôm nay áp mã **{promo.Code}** được giảm thêm {promo.Value}.");
            return sb.ToString();
        }

        private static string BuildFareListReply(OfflineCatalog cat)
        {
            var sb = new StringBuilder("💰 Giá vé các tuyến đang khai thác:\n");
            foreach (var r in cat.Routes)
            {
                sb.Append($"• **{r.ShortName}**: {FormatPrice(r.Price)}đ/vé — {FormatKm(r.Km)} km, ~{FormatHours(r.Hours)}");
                if (cat.RouteVehicles.TryGetValue(r.Name, out var vlist) && vlist.Count > 0)
                    sb.Append($" (xe {string.Join(", ", vlist)})");
                sb.Append('\n');
            }
            var promo = PickPromo(cat.Promos);
            if (promo != null)
                sb.Append($"\nĐặt hôm nay áp mã **{promo.Code}** được giảm thêm {promo.Value}. Bạn muốn đi tuyến nào ạ?");
            return sb.ToString().TrimEnd();
        }

        private static string BuildRouteScheduleReply(OfflineRoute route, OfflineCatalog cat)
        {
            var list = cat.Schedules
                .Where(s => string.Equals(s.Route, route.Name, StringComparison.OrdinalIgnoreCase))
                .Take(6)
                .ToList();
            if (list.Count == 0)
                return $"Hiện tuyến **{route.ShortName}** chưa có lịch khởi hành sắp tới. Vui lòng gọi hotline **1900 1234** để được hỗ trợ ạ.";

            var sb = new StringBuilder($"🕐 Lịch khởi hành sắp tới của tuyến **{route.ShortName}**:\n");
            foreach (var s in list)
                sb.Append($"• {s.Time} — xe {s.Vehicle}\n");
            sb.Append("Bạn muốn đặt vé chuyến nào ạ?");
            return sb.ToString();
        }

        private static string BuildScheduleListReply(OfflineCatalog cat)
        {
            if (cat.Schedules.Count == 0)
                return "🕐 Hiện chưa có lịch khởi hành sắp tới trong hệ thống. Vui lòng gọi hotline **1900 1234** để được hỗ trợ ạ.";

            var sb = new StringBuilder("🕐 Lịch khởi hành sắp tới:\n");
            foreach (var s in cat.Schedules.Take(6))
            {
                var r = cat.Routes.FirstOrDefault(x => string.Equals(x.Name, s.Route, StringComparison.OrdinalIgnoreCase));
                sb.Append($"• **{r?.ShortName ?? s.Route}** – {s.Time} (xe {s.Vehicle})\n");
            }
            sb.Append("Bạn muốn đặt vé tuyến nào ạ?");
            return sb.ToString();
        }

        private static string BuildRouteStationReply(OfflineRoute route, OfflineCatalog cat)
        {
            if (cat.RouteStations.TryGetValue(route.Name, out var list) && list.Count > 0)
            {
                var sb = new StringBuilder($"📍 Điểm đón/trả khách của tuyến **{route.ShortName}**:\n");
                foreach (var s in list)
                    sb.Append($"• {s}\n");
                sb.Append("Bạn muốn lên xe tại điểm nào ạ?");
                return sb.ToString();
            }
            return BuildStationListReply(cat);
        }

        private static string BuildStationListReply(OfflineCatalog cat)
        {
            if (cat.Stations.Count == 0)
                return "Hiện chưa có thông tin bến xe. Vui lòng gọi hotline **1900 1234** để được hỗ trợ ạ.";

            var sb = new StringBuilder("📍 Các bến xe & điểm đón trả khách:\n");
            foreach (var st in cat.Stations)
                sb.Append($"• **{st.Name}** ({st.City})\n");
            sb.Append("Bạn cần tìm điểm đón cho tuyến nào ạ?");
            return sb.ToString();
        }

        private static string BuildRouteVehicleReply(OfflineRoute route, OfflineCatalog cat)
        {
            if (cat.RouteVehicles.TryGetValue(route.Name, out var list) && list.Count > 0)
                return $"🚌 Tuyến **{route.ShortName}** đang được phục vụ bởi: **{string.Join("**, **", list)}**. Bạn muốn chọn loại xe nào ạ?";
            return BuildVehicleListReply(cat);
        }

        private static string BuildVehicleListReply(OfflineCatalog cat)
        {
            if (cat.Vehicles.Count == 0)
                return "Hiện chưa có thông tin loại xe. Vui lòng gọi hotline **1900 1234** để được hỗ trợ ạ.";

            var sb = new StringBuilder("🚌 Các loại xe nhà xe đang phục vụ:\n");
            foreach (var v in cat.Vehicles)
                sb.Append($"• **{v.Type}** — {v.Seats} chỗ\n");
            sb.Append("Bạn ưu tiên loại xe nào cho chuyến đi ạ?");
            return sb.ToString();
        }

        private static string BuildPromoReply(OfflineCatalog cat)
        {
            if (cat.Promos.Count == 0)
                return "Hiện chưa có chương trình khuyến mãi nào đang áp dụng ạ.";

            var sb = new StringBuilder("🎁 Chương trình ưu đãi đang áp dụng:\n");
            foreach (var p in cat.Promos)
                sb.Append($"• Mã **{p.Code}** — {p.Name} (giảm {p.Value}, đến {p.EndDate})\n");
            sb.Append("Bạn nhập mã ở bước thanh toán khi đặt vé nhé. Cần tư vấn thêm gì không ạ?");
            return sb.ToString();
        }

        private static string BuildBookingReply(string shortRoute)
        {
            string ending = string.IsNullOrEmpty(shortRoute)
                ? "Bạn muốn đặt vé tuyến nào và ngày nào ạ?"
                : $"Bạn muốn đặt vé tuyến **{shortRoute}** vào ngày nào ạ?";
            return "🎫 Để đặt vé, bạn có thể:\n" +
                   "• Vào mục **Đặt Vé Xe** trên thanh công cụ, chọn tuyến, chuyến và ghế mong muốn\n" +
                   "• Hoặc gọi hotline **1900 1234** (miễn phí, 8:00–22:00)\n\n" +
                   ending;
        }

        private static string BuildRefundReply()
            => "🔄 Chính sách đổi/hoàn vé:\n" +
               "• Trước 24h: hoàn 80% giá vé\n" +
               "• Trước 12h: hoàn 50% giá vé\n" +
               "• Dưới 12h: không hoàn tiền\n\n" +
               "Để đổi/hoàn vé, vui lòng liên hệ hotline **1900 1234**. Bạn cần hỗ trợ thêm gì không ạ?";

        private static string BuildGreetingReply()
            => "👋 Xin chào! Tôi là trợ lý ảo của nhà xe **VanTai Express**.\n\n" +
               "Tôi có thể giúp bạn tư vấn về:\n" +
               "🎫 Giá vé & đặt vé\n" +
               "🕐 Lịch trình xe chạy\n" +
               "📍 Điểm đón/trả khách\n" +
               "🚌 Các loại xe\n\n" +
               "Bạn cần hỗ trợ gì ạ?";

        private static string BuildUnknownRouteReply(string? destination, OfflineCatalog cat)
        {
            var sb = new StringBuilder();
            sb.Append(string.IsNullOrWhiteSpace(destination)
                ? "Xin lỗi, nhà xe **VanTai Express** hiện chưa khai thác tuyến đến địa điểm bạn hỏi.\n\n"
                : $"Xin lỗi, nhà xe **VanTai Express** hiện chưa khai thác tuyến đến **{destination}**.\n\n");
            if (cat.Routes.Count > 0)
            {
                sb.Append("Các tuyến nhà xe đang khai thác:\n");
                foreach (var r in cat.Routes)
                    sb.Append($"• {r.ShortName} — {FormatPrice(r.Price)}đ/vé ({FormatKm(r.Km)} km, ~{FormatHours(r.Hours)})\n");
                sb.Append('\n');
            }
            sb.Append("Bạn có thể chọn một tuyến phù hợp hoặc gọi hotline **1900 1234** (8:00–22:00) để được tư vấn thêm ạ.");
            return sb.ToString();
        }

        private static string BuildGenericReply()
            => "Xin lỗi, câu hỏi này nằm ngoài phạm vi hỗ trợ của trợ lý ảo **VanTai Express**.\n\n" +
               "Tôi chỉ có thể tư vấn về tuyến xe, **giá vé**, **lịch trình**, **điểm đón**, **loại xe** và **khuyến mãi** của nhà xe.\n\n" +
               "Bạn cần thông tin gì cho chuyến đi ạ?";

        private static OfflineRoute? MatchRoute(string q, OfflineCatalog cat)
        {
            OfflineRoute? best = null;
            int bestScore = 0;
            foreach (var r in cat.Routes)
            {
                int score = 0;
                foreach (string ep in r.Endpoints)
                {
                    if (EndpointMatches(q, ep)) score++;
                }
                if (score > bestScore)
                {
                    bestScore = score;
                    best = r;
                }
            }
            return best;
        }

        private static bool EndpointMatches(string q, string endpoint)
        {
            foreach (string alias in EndpointAliases(endpoint))
            {
                if (alias.Length >= 2 && q.Contains(alias)) return true;
            }
            return false;
        }

        private static IEnumerable<string> EndpointAliases(string endpoint)
        {
            yield return endpoint;
            if (endpoint.Contains("ho chi minh"))
            {
                yield return "sai gon";
                yield return "tphcm";
                yield return "hcm";
            }
        }

        private static OfflinePromo? PickPromo(List<OfflinePromo> promos)
        {
            OfflinePromo? best = null;
            decimal bestPct = -1;
            foreach (var p in promos)
            {
                if (p.Value.EndsWith("%") &&
                    decimal.TryParse(p.Value.TrimEnd('%').Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var pct) &&
                    pct > bestPct)
                {
                    bestPct = pct;
                    best = p;
                }
            }
            return best ?? promos.FirstOrDefault();
        }

        private static string NormalizeText(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            string s = input.ToLowerInvariant().Replace('đ', 'd');
            s = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"\s+", " ").Trim();
        }

        private static string NormalizePlace(string s)
        {
            string n = NormalizeText(s);
            foreach (string prefix in new[] { "tp. ", "tp ", "thanh pho " })
            {
                if (n.StartsWith(prefix, StringComparison.Ordinal))
                    n = n[prefix.Length..].Trim();
            }
            return n;
        }

        private static string[] SplitEndpoints(string routeName)
        {
            string main = routeName;
            int paren = main.IndexOf(" (", StringComparison.Ordinal);
            if (paren > 0) main = main[..paren];
            return main.Split(new[] { " - ", " – ", " — " }, StringSplitOptions.RemoveEmptyEntries)
                .Select(NormalizePlace)
                .Where(s => s.Length > 0)
                .ToArray();
        }

        private static string ShortRouteName(string routeName)
        {
            string main = routeName;
            int paren = main.IndexOf(" (", StringComparison.Ordinal);
            if (paren > 0) main = main[..paren];
            return main.Replace(" - ", " – ").Trim();
        }

        private static decimal ParseInvariant(string raw)
            => decimal.TryParse(raw.Replace(',', '.').Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

        private static string FormatKm(string raw)
        {
            decimal km = ParseInvariant(raw);
            return km <= 0 ? raw : km.ToString("0.##", CultureInfo.GetCultureInfo("vi-VN"));
        }

        private static string FormatHours(string raw)
        {
            decimal h = ParseInvariant(raw);
            if (h <= 0) return raw + "h";
            int hours = (int)decimal.Truncate(h);
            int mins = (int)Math.Round((h - hours) * 60m);
            if (mins >= 60) { hours++; mins = 0; }
            return mins == 0 ? $"{hours}h" : $"{hours}h{mins:00}";
        }

        private static string FormatPrice(string raw)
        {
            string s = raw.Replace(",", "").Trim();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return ((long)Math.Round(v)).ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
            return raw;
        }
    }
}
