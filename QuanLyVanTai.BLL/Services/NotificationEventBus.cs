using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Kênh phát sự kiện thông báo nghiệp vụ (Email vé, SMS OTP, Thanh toán) để UI System Tray hiển thị balloon tip.
    /// </summary>
    public static class NotificationEventBus
    {
        public static event Action<TrayAlertMessage>? NotificationRaised;

        public static void Publish(string title, string message, bool isError = false)
        {
            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(message))
                return;

            try
            {
                NotificationRaised?.Invoke(new TrayAlertMessage
                {
                    Title = title,
                    Message = message,
                    IsError = isError
                });
            }
            catch
            {
                // Không để lỗi UI listener ảnh hưởng luồng nghiệp vụ
            }
        }
    }
}
