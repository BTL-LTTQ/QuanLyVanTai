using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    public interface IAuthService
    {
        Task<LoginResultDto> LoginAsync(LoginRequestDto request);
        Task<PasswordResetResultDto> RequestRegistrationOtpAsync(string email, string? username = null);
        Task<RegisterResultDto> RegisterAsync(RegisterRequestDto request);
        Task<PasswordResetResultDto> RequestPasswordResetOtpAsync(string email);
        Task<PasswordResetResultDto> VerifyPasswordResetOtpAsync(string email, string otp);
        Task<PasswordResetResultDto> ResetPasswordWithOtpAsync(string email, string otp, string newPassword);
        Task<ChangePasswordResultDto> ChangePasswordAsync(int accountId, string oldPassword, string newPassword);
        Task<UserProfileDto?> GetProfileAsync(int accountId);
        Task<ProfileUpdateResultDto> UpdateProfileAsync(int accountId, string fullName, string? phone, string? email);
    }
}
