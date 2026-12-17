namespace QuanLyVanTai.BLL.DTOs
{
    /// <summary>
    /// Cấu hình gửi SMS OTP qua REST API nhà cung cấp (trong appsettings.json).
    /// </summary>
    public class SmsSettingsDto
    {
        public string Provider { get; set; } = "RestApi";
        public string EndpointUrl { get; set; } = "https://api.sms-gateway.example.com/v1/messages";
        public string ApiKey { get; set; } = string.Empty;
        public string SenderName { get; set; } = "QLVT_BUS";
        public int TimeoutMs { get; set; } = 10000;
    }

    public class SmsSendResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public string? MessageId { get; set; }
        public bool IsSimulated { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }

    public class NotificationLogEntryDto
    {
        public string Channel { get; set; } = "Email"; // Email | SMS
        public string Recipient { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string? ContentSummary { get; set; }
        public string Status { get; set; } = "Success"; // Success | Failed
        public string? ErrorMessage { get; set; }
        public string? Provider { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }

    public class NotificationHistoryDto
    {
        public int Id { get; set; }
        public string Channel { get; set; } = string.Empty;
        public string Recipient { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string? ContentSummary { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public string? Provider { get; set; }
        public DateTime SentAt { get; set; }
    }

    public class TrayAlertMessage
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsError { get; set; }
    }
}
