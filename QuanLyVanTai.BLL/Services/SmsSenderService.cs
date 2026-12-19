using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Core.Logging;
using Core.Security;
using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Dịch vụ gửi SMS qua REST API bất đồng bộ; tự động chuyển sang chế độ mô phỏng ghi log khi chưa cấu hình API key.
    /// </summary>
    public class SmsSenderService : ISmsSenderService
    {
        private static readonly HttpClient DefaultHttpClient = new();

        private readonly SmsSettingsDto _settings;
        private readonly HttpClient _httpClient;
        private readonly INotificationHistoryService? _historyService;

        public SmsSettingsDto Settings => _settings;

        public SmsSenderService(
            SmsSettingsDto? settings = null,
            HttpClient? httpClient = null,
            INotificationHistoryService? historyService = null)
        {
            _settings = settings ?? LoadSettings();
            _httpClient = httpClient ?? DefaultHttpClient;
            _historyService = historyService;
        }

        public static SmsSettingsDto LoadSettings()
        {
            try
            {
                string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("SmsSettings", out var section))
                    {
                        var settings = JsonSerializer.Deserialize<SmsSettingsDto>(
                            section.GetRawText(),
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (settings != null)
                        {
                            settings.ApiKey = DpapiProtector.Resolve(settings.ApiKey);
                            return settings;
                        }
                    }
                }
            }
            catch
            {
                // Dùng cấu hình mặc định nếu đọc appsettings.json thất bại
            }

            return new SmsSettingsDto();
        }

        public Task<SmsSendResultDto> SendOtpSmsAsync(
            string phoneNumber,
            string otpCode,
            int expiryMinutes = 15,
            CancellationToken cancellationToken = default)
        {
            string message = $"QLVTBUSLINE - Ma OTP xac thuc ung dung QLVT: {otpCode}. Quy khach vui long su dung ma nay de xac nhan. Moi thac mac xin lien he 1900 1234";
            return SendSmsAsync(phoneNumber, message, purpose: "SMS OTP Quên mật khẩu", cancellationToken);
        }

        public async Task<SmsSendResultDto> SendSmsAsync(
            string phoneNumber,
            string content,
            string? purpose = null,
            CancellationToken cancellationToken = default)
        {
            var result = new SmsSendResultDto { SentAt = DateTime.UtcNow };
            string subject = string.IsNullOrWhiteSpace(purpose) ? "SMS Thông báo" : purpose.Trim();

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                result.Success = false;
                result.ErrorMessage = "Số điện thoại người nhận không được để trống.";
                await TryLogHistoryAsync(phoneNumber ?? string.Empty, subject, content, result, "SmsValidation", cancellationToken).ConfigureAwait(false);
                return result;
            }

            string cleanPhone = phoneNumber.Trim();
            if (string.IsNullOrWhiteSpace(content))
            {
                result.Success = false;
                result.ErrorMessage = "Nội dung SMS không được để trống.";
                await TryLogHistoryAsync(cleanPhone, subject, content, result, "SmsValidation", cancellationToken).ConfigureAwait(false);
                return result;
            }

            bool isPlaceholder = string.IsNullOrWhiteSpace(_settings.ApiKey) ||
                                 _settings.ApiKey.Contains("YOUR_SMS_API_KEY_HERE", StringComparison.OrdinalIgnoreCase) ||
                                 string.IsNullOrWhiteSpace(_settings.EndpointUrl);

            if (isPlaceholder)
            {
                result.Success = true;
                result.IsSimulated = true;
                result.MessageId = $"SMS_MOCK_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}"[..28];
                result.Message = $"[Mô phỏng SMS] Đã gửi SMS tới {cleanPhone} (Sender: {_settings.SenderName}).";

                LoggerService.Warning(
                    "[SmsSenderService] [CHẾ ĐỘ MÔ PHỎNG] Chưa cấu hình SmsSettings:ApiKey. Gửi SMS tới {Phone} ({Sender}): {Content}",
                    cleanPhone, _settings.SenderName, content);

                await TryLogHistoryAsync(cleanPhone, subject, content, result, "SmsMock", cancellationToken).ConfigureAwait(false);
                NotificationEventBus.Publish("SMS OTP (Mô phỏng)", $"Đã tạo SMS tới {cleanPhone}");
                return result;
            }

            try
            {
                var payload = new
                {
                    to = cleanPhone,
                    sender = _settings.SenderName,
                    message = content
                };

                string jsonPayload = JsonSerializer.Serialize(payload);
                using var request = new HttpRequestMessage(HttpMethod.Post, _settings.EndpointUrl)
                {
                    Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey.Trim());

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                int timeoutMs = _settings.TimeoutMs > 0 ? _settings.TimeoutMs : 10000;
                timeoutCts.CancelAfter(timeoutMs);

                using var response = await _httpClient.SendAsync(request, timeoutCts.Token).ConfigureAwait(false);
                string responseBody = await response.Content.ReadAsStringAsync(timeoutCts.Token).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    result.Success = true;
                    result.IsSimulated = false;
                    result.MessageId = ExtractMessageId(responseBody) ?? $"SMS_{DateTime.UtcNow:yyyyMMddHHmmss}";
                    result.Message = $"Đã gửi SMS thành công tới {cleanPhone}.";

                    LoggerService.Info("[SmsSenderService] Gửi SMS thành công tới {Phone} (MessageId: {MsgId}).",
                        cleanPhone, result.MessageId);

                    await TryLogHistoryAsync(cleanPhone, subject, content, result, "SmsRestApi", cancellationToken).ConfigureAwait(false);
                    NotificationEventBus.Publish("Gửi SMS thành công", $"Đã gửi SMS tới {cleanPhone}");
                }
                else
                {
                    result.Success = false;
                    result.ErrorMessage = $"SMS API trả về mã lỗi {(int)response.StatusCode}: {responseBody}";
                    LoggerService.Error(null, "[SmsSenderService] Gửi SMS thất bại tới {Phone}: {Error}", cleanPhone, result.ErrorMessage);

                    await TryLogHistoryAsync(cleanPhone, subject, content, result, "SmsRestApi", cancellationToken).ConfigureAwait(false);
                    NotificationEventBus.Publish("Gửi SMS thất bại", $"Không gửi được SMS tới {cleanPhone}", isError: true);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Lỗi kết nối SMS API: {ex.Message}";
                LoggerService.Error(ex, "[SmsSenderService] Ngoại lệ khi gửi SMS tới {Phone}", cleanPhone);

                await TryLogHistoryAsync(cleanPhone, subject, content, result, "SmsRestApi", cancellationToken).ConfigureAwait(false);
                NotificationEventBus.Publish("Gửi SMS thất bại", $"Lỗi gửi SMS tới {cleanPhone}", isError: true);
            }

            return result;
        }

        private async Task TryLogHistoryAsync(
            string recipient,
            string subject,
            string content,
            SmsSendResultDto result,
            string provider,
            CancellationToken cancellationToken)
        {
            if (_historyService == null)
                return;

            await _historyService.LogAsync(new NotificationLogEntryDto
            {
                Channel = "SMS",
                Recipient = recipient,
                Subject = subject,
                ContentSummary = content,
                Status = result.Success ? "Success" : "Failed",
                ErrorMessage = result.ErrorMessage,
                Provider = provider,
                SentAt = result.SentAt
            }, cancellationToken).ConfigureAwait(false);
        }

        private static string? ExtractMessageId(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (doc.RootElement.TryGetProperty("messageId", out var idEl))
                        return idEl.GetString();
                    if (doc.RootElement.TryGetProperty("id", out var idEl2))
                        return idEl2.GetString();
                }
            }
            catch
            {
                // Phản hồi không phải JSON thì bỏ qua
            }

            return null;
        }
    }
}
