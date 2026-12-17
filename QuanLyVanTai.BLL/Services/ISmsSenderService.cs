using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Interface dịch vụ gửi tin nhắn SMS bất đồng bộ (hỗ trợ OTP quên mật khẩu và thông báo).
    /// </summary>
    public interface ISmsSenderService
    {
        Task<SmsSendResultDto> SendSmsAsync(
            string phoneNumber,
            string content,
            string? purpose = null,
            CancellationToken cancellationToken = default);

        Task<SmsSendResultDto> SendOtpSmsAsync(
            string phoneNumber,
            string otpCode,
            int expiryMinutes = 15,
            CancellationToken cancellationToken = default);
    }
}
