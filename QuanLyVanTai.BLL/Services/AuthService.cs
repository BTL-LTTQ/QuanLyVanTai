using System.Collections.Concurrent;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Core.Helpers;
using Core.Logging;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    public class AuthService : IAuthService
    {
        private const int MaxFailedAttempts = 5;
        private const int LockoutMinutes = 5;
        private const int MaxOtpAttempts = 5;
        private const int OtpExpiryMinutes = 15;

        private readonly AppDbContext _db;
        private readonly IEmailService? _emailService;
        private readonly ISmsSenderService? _smsSenderService;
        private readonly ConcurrentDictionary<int, int> _otpFailedAttempts = new();

        public AuthService(
            AppDbContext? db = null,
            IEmailService? emailService = null,
            ISmsSenderService? smsSenderService = null)
        {
            _db = db ?? new AppDbContext();
            _emailService = emailService;
            _smsSenderService = smsSenderService;
        }

        public async Task<LoginResultDto> LoginAsync(LoginRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return new LoginResultDto
                {
                    Success = false,
                    Message = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu."
                };
            }

            try
            {
                string cleanUsername = request.Username.Trim();
                var account = await _db.Accounts.FirstOrDefaultAsync(a =>
                    a.Username.ToLower() == cleanUsername.ToLower() ||
                    (a.Email != null && a.Email.ToLower() == cleanUsername.ToLower())
                );

                if (account == null)
                {
                    return new LoginResultDto
                    {
                        Success = false,
                        Message = "Tên đăng nhập hoặc mật khẩu không chính xác."
                    };
                }

                // Kiểm tra trạng thái khóa tài khoản
                if (account.Status == "Locked" || (account.LockoutEndTime.HasValue && account.LockoutEndTime.Value > DateTime.UtcNow))
                {
                    if (account.LockoutEndTime.HasValue && account.LockoutEndTime.Value > DateTime.UtcNow)
                    {
                        int remainingMinutes = (int)Math.Ceiling((account.LockoutEndTime.Value - DateTime.UtcNow).TotalMinutes);
                        return new LoginResultDto
                        {
                            Success = false,
                            IsLocked = true,
                            LockoutRemainingMinutes = Math.Max(1, remainingMinutes),
                            Message = $"Tài khoản đang bị tạm khóa do nhập sai mật khẩu quá {MaxFailedAttempts} lần. Vui lòng thử lại sau {remainingMinutes} phút."
                        };
                    }
                    else if (account.LockoutEndTime.HasValue && account.LockoutEndTime.Value <= DateTime.UtcNow)
                    {
                        // Hết thời gian khóa -> tự động mở khóa
                        account.LockoutEndTime = null;
                        account.FailedLoginAttempts = 0;
                        account.Status = "Active";
                        await _db.SaveChangesAsync();
                    }
                    else
                    {
                        return new LoginResultDto
                        {
                            Success = false,
                            IsLocked = true,
                            Message = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên."
                        };
                    }
                }

                // Xác thực mật khẩu với Hash + Salt
                bool isPasswordValid = SecurityHelper.VerifyPassword(
                    request.Password,
                    account.PasswordHash,
                    account.PasswordSalt,
                    out bool needsUpgrade
                );

                if (!isPasswordValid)
                {
                    account.FailedLoginAttempts++;

                    if (account.FailedLoginAttempts >= MaxFailedAttempts)
                    {
                        account.LockoutEndTime = DateTime.UtcNow.AddMinutes(LockoutMinutes);
                        account.Status = "Locked";
                        await _db.SaveChangesAsync();

                        // [SECURITY LOG] Tài khoản bị khóa do nhập sai nhiều lần
                        LoggerService.Warning(
                            "[SECURITY] Tài khoản [{Username}] bị TẠM KHÓA sau {Attempts} lần nhập sai mật khẩu liên tiếp.",
                            account.Username, MaxFailedAttempts);

                        return new LoginResultDto
                        {
                            Success = false,
                            IsLocked = true,
                            LockoutRemainingMinutes = LockoutMinutes,
                            Message = $"Bạn đã nhập sai mật khẩu {MaxFailedAttempts} lần liên tiếp. Tài khoản đã bị tạm khóa trong {LockoutMinutes} phút."
                        };
                    }
                    else
                    {
                        await _db.SaveChangesAsync();
                        int remaining = MaxFailedAttempts - account.FailedLoginAttempts;

                        // [SECURITY LOG] Nhập sai mật khẩu
                        LoggerService.Warning(
                            "[SECURITY] Đăng nhập thất bại cho [{Username}] - Lần sai thứ {Attempt}/{Max}, còn {Remaining} lần.",
                            account.Username, account.FailedLoginAttempts, MaxFailedAttempts, remaining);

                        return new LoginResultDto
                        {
                            Success = false,
                            RemainingAttempts = remaining,
                            Message = $"Mật khẩu không chính xác! Bạn còn {remaining} lần thử trước khi tài khoản bị khóa."
                        };
                    }
                }

                // Đăng nhập thành công -> Reset số lần nhập sai
                account.FailedLoginAttempts = 0;
                account.LockoutEndTime = null;

                // Tự động nâng cấp mật khẩu nếu tài khoản cũ chưa có Salt (Seed ban đầu)
                if (needsUpgrade || string.IsNullOrEmpty(account.PasswordSalt))
                {
                    string newSalt = SecurityHelper.GenerateSalt();
                    account.PasswordSalt = newSalt;
                    account.PasswordHash = SecurityHelper.HashPassword(request.Password, newSalt);
                    LoggerService.Info("[SECURITY] Mật khẩu của [{Username}] đã được nâng cấp lên PBKDF2+Salt.", account.Username);
                }

                await _db.SaveChangesAsync();

                // Lưu session người dùng
                SessionManager.SetCurrentUser(
                    account.Id,
                    account.Username,
                    account.FullName,
                    account.Email,
                    account.PhoneNumber,
                    account.Role
                );

                // Đồng bộ phiên phân quyền: menu + nhật ký (UpdatedBy) phải mang đúng vai trò thật
                UserSession.Login(account.Id, account.Username, account.FullName, account.Role);

                // Lưu cấu hình Remember Me
                SessionManager.SaveRememberMe(request.RememberMe, request.Username);

                // [SECURITY LOG] Đăng nhập thành công
                LoggerService.Info(
                    "[SECURITY] Đăng nhập thành công: [{Username}] - Vai trò: {Role}",
                    account.Username, account.Role);

                return new LoginResultDto
                {
                    Success = true,
                    Message = "Đăng nhập thành công!",
                    Account = account
                };
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "[SECURITY] Lỗi hệ thống trong quá trình đăng nhập.");
                return new LoginResultDto
                {
                    Success = false,
                    Message = $"Lỗi kết nối hệ thống trong quá trình đăng nhập: {ex.Message}"
                };
            }
        }

        public async Task<RegisterResultDto> RegisterAsync(RegisterRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return new RegisterResultDto { Success = false, Message = "Tên đăng nhập và mật khẩu không được để trống." };
            }

            if (request.Password != request.ConfirmPassword)
            {
                return new RegisterResultDto { Success = false, Message = "Mật khẩu xác nhận không trùng khớp." };
            }

            try
            {
                string cleanUsername = request.Username.Trim().ToLower();

                // Kiểm tra tên đăng nhập đã tồn tại chưa
                bool userExists = await _db.Accounts.AnyAsync(a => a.Username.ToLower() == cleanUsername);
                if (userExists)
                {
                    return new RegisterResultDto { Success = false, Message = "Tên đăng nhập đã được sử dụng. Vui lòng chọn tên khác." };
                }

                // Kiểm tra email nếu có
                if (!string.IsNullOrWhiteSpace(request.Email))
                {
                    string cleanEmail = request.Email.Trim().ToLower();
                    bool emailExists = await _db.Accounts.AnyAsync(a => a.Email != null && a.Email.ToLower() == cleanEmail);
                    if (emailExists)
                    {
                        return new RegisterResultDto { Success = false, Message = "Email này đã được đăng ký trong hệ thống." };
                    }
                }

                // Sinh Salt và băm mật khẩu
                string salt = SecurityHelper.GenerateSalt();
                string passwordHash = SecurityHelper.HashPassword(request.Password, salt);

                string? securityAnswerHash = null;
                if (!string.IsNullOrWhiteSpace(request.SecurityAnswer))
                {
                    securityAnswerHash = SecurityHelper.HashSecurityAnswer(request.SecurityAnswer, request.Username.Trim());
                }

                var newAccount = new Account
                {
                    Username = request.Username.Trim(),
                    PasswordHash = passwordHash,
                    PasswordSalt = salt,
                    FullName = string.IsNullOrWhiteSpace(request.FullName) ? request.Username.Trim() : request.FullName.Trim(),
                    Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim(),
                    Role = SystemRoles.Customer, // Mặc định tài khoản đăng ký mới là Khách hàng đặt vé
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow,
                    SecurityQuestion = string.IsNullOrWhiteSpace(request.SecurityQuestion) ? null : request.SecurityQuestion.Trim(),
                    SecurityAnswerHash = securityAnswerHash,
                    FailedLoginAttempts = 0
                };

                _db.Accounts.Add(newAccount);
                await _db.SaveChangesAsync();

                // [SECURITY LOG] Tài khoản mới được tạo thành công
                LoggerService.Info(
                    "[SECURITY] Tài khoản mới được tạo: [{Username}] - Email: {Email} - Vai trò: Staff",
                    newAccount.Username, newAccount.Email ?? "N/A");

                return new RegisterResultDto
                {
                    Success = true,
                    Message = "Đăng ký tài khoản thành công! Bạn có thể đăng nhập ngay.",
                    CreatedAccountId = newAccount.Id
                };
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "[SECURITY] Lỗi khi tạo tài khoản mới cho [{Username}].", request.Username);
                return new RegisterResultDto
                {
                    Success = false,
                    Message = $"Đã xảy ra lỗi khi tạo tài khoản: {ex.Message}"
                };
            }
        }

        public async Task<PasswordResetResultDto> RequestPasswordResetOtpAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return new PasswordResetResultDto { Success = false, Message = "Vui lòng nhập địa chỉ Email hoặc Tên đăng nhập." };
            }

            try
            {
                string trimmed = email.Trim();
                string clean = trimmed.ToLower();
                var account = await _db.Accounts.FirstOrDefaultAsync(a =>
                    (a.Email != null && a.Email.ToLower() == clean) ||
                    a.Username.ToLower() == clean ||
                    (a.PhoneNumber != null && a.PhoneNumber == trimmed));

                if (account == null)
                {
                    return new PasswordResetResultDto { Success = false, Message = "Không tìm thấy tài khoản nào khớp với thông tin đã nhập." };
                }

                string otp = SecurityHelper.GenerateNumericOtp(6);
                account.ResetToken = otp;
                account.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes);
                _otpFailedAttempts[account.Id] = 0;

                await _db.SaveChangesAsync();

                bool emailSent = false;
                if (!string.IsNullOrWhiteSpace(account.Email) && _emailService != null)
                {
                    try
                    {
                        var mailResult = await _emailService.SendEmailAsync(new EmailMessageDto
                        {
                            ToEmail = account.Email,
                            ToName = account.FullName,
                            Subject = "[QLVT Bus Lines] Mã xác thực OTP khôi phục mật khẩu",
                            BodyHtml = $"<p>Xin chào <strong>{account.FullName}</strong>,</p>" +
                                       $"<p>Mã OTP khôi phục mật khẩu của bạn là: <strong style='font-size:18px'>{otp}</strong></p>" +
                                       $"<p>Mã có hiệu lực trong <strong>{OtpExpiryMinutes} phút</strong> (tối đa {MaxOtpAttempts} lần nhập).</p>",
                            BodyText = $"Ma OTP khoi phuc mat khau cua ban la: {otp}. Hieu luc trong {OtpExpiryMinutes} phut."
                        });
                        emailSent = mailResult.Success;
                    }
                    catch (Exception mailEx)
                    {
                        LoggerService.Warning("[OTP] Gửi Email OTP cho [{Username}] thất bại: {Msg}", account.Username, mailEx.Message);
                    }
                }
                else if (!string.IsNullOrWhiteSpace(account.Email))
                {
                    // Trường hợp gọi AuthService không qua DI emailService
                    emailSent = true;
                }

                bool smsSent = false;
                bool smsSimulated = false;
                string smsStatusMessage;

                if (string.IsNullOrWhiteSpace(account.PhoneNumber))
                {
                    smsStatusMessage = "Tài khoản chưa có số điện thoại nên không gửi qua SMS.";
                }
                else
                {
                    var smsService = _smsSenderService ?? new SmsSenderService(
                        SmsSenderService.LoadSettings(),
                        null,
                        new NotificationHistoryService(_db));

                    var smsResult = await smsService.SendOtpSmsAsync(account.PhoneNumber, otp, OtpExpiryMinutes);
                    smsSent = smsResult.Success;
                    smsSimulated = smsResult.IsSimulated;
                    smsStatusMessage = smsResult.Success
                        ? (smsResult.IsSimulated
                            ? $"Đã mô phỏng gửi SMS OTP tới SĐT {MaskPhoneNumber(account.PhoneNumber)}."
                            : $"Đã gửi SMS OTP tới SĐT {MaskPhoneNumber(account.PhoneNumber)}.")
                        : $"Gửi SMS OTP thất bại: {smsResult.ErrorMessage}";
                }

                var channels = new List<string>();
                if (emailSent && !string.IsNullOrWhiteSpace(account.Email))
                    channels.Add($"Email ({account.Email})");
                if (smsSent && !string.IsNullOrWhiteSpace(account.PhoneNumber))
                    channels.Add(smsSimulated ? $"SMS mô phỏng ({MaskPhoneNumber(account.PhoneNumber)})" : $"SMS ({MaskPhoneNumber(account.PhoneNumber)})");

                string channelSummary = channels.Count > 0
                    ? string.Join(" và ", channels)
                    : "hệ thống";

                string message = $"Mã xác thực OTP đã được gửi đến {channelSummary} (hiệu lực {OtpExpiryMinutes} phút, tối đa {MaxOtpAttempts} lần nhập).";
                if (string.IsNullOrWhiteSpace(account.PhoneNumber))
                {
                    message += $"\nLưu ý: {smsStatusMessage}";
                }
                else if (!smsSent)
                {
                    message += $"\nLưu ý SMS: {smsStatusMessage}";
                }

                NotificationEventBus.Publish(
                    "Đã gửi mã OTP",
                    $"OTP khôi phục mật khẩu cho [{account.Username}] đã được gửi qua {channelSummary}.");

                return new PasswordResetResultDto
                {
                    Success = true,
                    Message = message,
                    GeneratedOtp = otp,
                    EmailSent = emailSent,
                    SmsSent = smsSent,
                    SmsSimulated = smsSimulated,
                    SmsStatusMessage = smsStatusMessage,
                    RemainingOtpAttempts = MaxOtpAttempts
                };
            }
            catch (Exception ex)
            {
                return new PasswordResetResultDto { Success = false, Message = $"Lỗi khi gửi mã xác thực: {ex.Message}" };
            }
        }

        private static string MaskPhoneNumber(string phone)
        {
            string trimmed = phone.Trim();
            if (trimmed.Length <= 4)
                return trimmed;
            return new string('*', trimmed.Length - 4) + trimmed[^4..];
        }

        public async Task<PasswordResetResultDto> ResetPasswordWithOtpAsync(string email, string otp, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(newPassword))
            {
                return new PasswordResetResultDto { Success = false, Message = "Vui lòng nhập đầy đủ email, mã OTP và mật khẩu mới." };
            }

            try
            {
                string trimmed = email.Trim();
                string clean = trimmed.ToLower();
                var account = await _db.Accounts.FirstOrDefaultAsync(a =>
                    (a.Email != null && a.Email.ToLower() == clean) ||
                    a.Username.ToLower() == clean ||
                    (a.PhoneNumber != null && a.PhoneNumber == trimmed));
                if (account == null)
                {
                    return new PasswordResetResultDto { Success = false, Message = "Không tìm thấy tài khoản." };
                }

                if (string.IsNullOrEmpty(account.ResetToken))
                {
                    return new PasswordResetResultDto { Success = false, Message = "Mã xác thực OTP không tồn tại hoặc đã bị hủy. Vui lòng yêu cầu mã mới." };
                }

                if (!account.ResetTokenExpiry.HasValue || account.ResetTokenExpiry.Value < DateTime.UtcNow)
                {
                    account.ResetToken = null;
                    account.ResetTokenExpiry = null;
                    _otpFailedAttempts.TryRemove(account.Id, out _);
                    await _db.SaveChangesAsync();
                    return new PasswordResetResultDto { Success = false, Message = "Mã xác thực OTP đã hết hạn. Vui lòng yêu cầu mã mới." };
                }

                if (account.ResetToken != otp.Trim())
                {
                    int attempts = _otpFailedAttempts.AddOrUpdate(account.Id, 1, (_, current) => current + 1);
                    int remaining = Math.Max(0, MaxOtpAttempts - attempts);

                    if (remaining == 0)
                    {
                        account.ResetToken = null;
                        account.ResetTokenExpiry = null;
                        _otpFailedAttempts.TryRemove(account.Id, out _);
                        await _db.SaveChangesAsync();

                        return new PasswordResetResultDto
                        {
                            Success = false,
                            RemainingOtpAttempts = 0,
                            Message = $"Bạn đã nhập sai mã OTP quá {MaxOtpAttempts} lần. Mã OTP đã bị hủy, vui lòng yêu cầu mã mới."
                        };
                    }

                    return new PasswordResetResultDto
                    {
                        Success = false,
                        RemainingOtpAttempts = remaining,
                        Message = $"Mã xác thực OTP không chính xác. Bạn còn {remaining} lần thử."
                    };
                }

                // Cập nhật mật khẩu mới bằng Salt + PBKDF2
                string newSalt = SecurityHelper.GenerateSalt();
                account.PasswordSalt = newSalt;
                account.PasswordHash = SecurityHelper.HashPassword(newPassword, newSalt);

                // Hủy mã OTP và mở khóa tài khoản nếu đang bị khóa
                account.ResetToken = null;
                account.ResetTokenExpiry = null;
                _otpFailedAttempts.TryRemove(account.Id, out _);
                account.FailedLoginAttempts = 0;
                account.LockoutEndTime = null;
                account.Status = "Active";

                await _db.SaveChangesAsync();

                return new PasswordResetResultDto
                {
                    Success = true,
                    Message = "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập bằng mật khẩu mới."
                };
            }
            catch (Exception ex)
            {
                return new PasswordResetResultDto { Success = false, Message = $"Lỗi khi đặt lại mật khẩu: {ex.Message}" };
            }
        }

        public async Task<SecurityQuestionResultDto> GetSecurityQuestionAsync(string usernameOrEmail)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail))
            {
                return new SecurityQuestionResultDto { Success = false, Message = "Vui lòng nhập tên đăng nhập hoặc email." };
            }

            try
            {
                string clean = usernameOrEmail.Trim().ToLower();
                var account = await _db.Accounts.FirstOrDefaultAsync(a =>
                    a.Username.ToLower() == clean || (a.Email != null && a.Email.ToLower() == clean));

                if (account == null)
                {
                    return new SecurityQuestionResultDto { Success = false, Message = "Không tìm thấy tài khoản." };
                }

                if (string.IsNullOrWhiteSpace(account.SecurityQuestion))
                {
                    return new SecurityQuestionResultDto
                    {
                        Success = false,
                        Message = "Tài khoản này chưa thiết lập câu hỏi bảo mật. Vui lòng khôi phục qua Email."
                    };
                }

                return new SecurityQuestionResultDto
                {
                    Success = true,
                    SecurityQuestion = account.SecurityQuestion
                };
            }
            catch (Exception ex)
            {
                return new SecurityQuestionResultDto { Success = false, Message = $"Lỗi hệ thống: {ex.Message}" };
            }
        }

        public async Task<PasswordResetResultDto> ResetPasswordWithSecurityQuestionAsync(string usernameOrEmail, string answer, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(answer) || string.IsNullOrWhiteSpace(newPassword))
            {
                return new PasswordResetResultDto { Success = false, Message = "Vui lòng nhập đầy đủ thông tin." };
            }

            try
            {
                string clean = usernameOrEmail.Trim().ToLower();
                var account = await _db.Accounts.FirstOrDefaultAsync(a =>
                    a.Username.ToLower() == clean || (a.Email != null && a.Email.ToLower() == clean));

                if (account == null)
                {
                    return new PasswordResetResultDto { Success = false, Message = "Không tìm thấy tài khoản." };
                }

                if (string.IsNullOrWhiteSpace(account.SecurityAnswerHash))
                {
                    return new PasswordResetResultDto { Success = false, Message = "Tài khoản chưa thiết lập câu trả lời bảo mật." };
                }

                bool isAnswerValid = SecurityHelper.VerifySecurityAnswer(answer, account.SecurityAnswerHash, account.Username);
                if (!isAnswerValid)
                {
                    return new PasswordResetResultDto { Success = false, Message = "Câu trả lời bảo mật không chính xác." };
                }

                // Cập nhật mật khẩu mới
                string newSalt = SecurityHelper.GenerateSalt();
                account.PasswordSalt = newSalt;
                account.PasswordHash = SecurityHelper.HashPassword(newPassword, newSalt);

                account.FailedLoginAttempts = 0;
                account.LockoutEndTime = null;
                account.Status = "Active";

                await _db.SaveChangesAsync();

                return new PasswordResetResultDto
                {
                    Success = true,
                    Message = "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập bằng mật khẩu mới."
                };
            }
            catch (Exception ex)
            {
                return new PasswordResetResultDto { Success = false, Message = $"Lỗi khi đặt lại mật khẩu: {ex.Message}" };
            }
        }

        public async Task<ChangePasswordResultDto> ChangePasswordAsync(int accountId, string oldPassword, string newPassword)
        {
            if (accountId <= 0)
            {
                return new ChangePasswordResultDto { Success = false, Message = "Tài khoản không hợp lệ." };
            }

            if (string.IsNullOrEmpty(oldPassword))
            {
                return new ChangePasswordResultDto { Success = false, Message = "Vui lòng nhập mật khẩu hiện tại." };
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                return new ChangePasswordResultDto { Success = false, Message = "Mật khẩu mới phải có ít nhất 6 ký tự." };
            }

            try
            {
                var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == accountId);
                if (account == null)
                {
                    return new ChangePasswordResultDto { Success = false, Message = "Không tìm thấy tài khoản." };
                }

                bool isOldPasswordValid = SecurityHelper.VerifyPassword(
                    oldPassword,
                    account.PasswordHash,
                    account.PasswordSalt,
                    out _);

                if (!isOldPasswordValid)
                {
                    LoggerService.Warning("[SECURITY] Đổi mật khẩu thất bại cho [{Username}]: sai mật khẩu hiện tại.", account.Username);
                    return new ChangePasswordResultDto
                    {
                        Success = false,
                        IsOldPasswordIncorrect = true,
                        Message = "Mật khẩu hiện tại không đúng"
                    };
                }

                if (newPassword == oldPassword)
                {
                    return new ChangePasswordResultDto
                    {
                        Success = false,
                        Message = "Mật khẩu mới phải khác mật khẩu hiện tại"
                    };
                }

                string newSalt = SecurityHelper.GenerateSalt();
                account.PasswordSalt = newSalt;
                account.PasswordHash = SecurityHelper.HashPassword(newPassword, newSalt);
                account.FailedLoginAttempts = 0;
                account.LockoutEndTime = null;

                await _db.SaveChangesAsync();

                LoggerService.Info("[SECURITY] Tài khoản [{Username}] đã tự đổi mật khẩu thành công.", account.Username);

                return new ChangePasswordResultDto
                {
                    Success = true,
                    Message = "Đổi mật khẩu thành công!"
                };
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "[SECURITY] Lỗi hệ thống khi đổi mật khẩu cho AccountId={AccountId}.", accountId);
                return new ChangePasswordResultDto { Success = false, Message = $"Lỗi khi đổi mật khẩu: {ex.Message}" };
            }
        }

        public async Task<UserProfileDto?> GetProfileAsync(int accountId)
        {
            if (accountId <= 0)
                return null;

            var account = await _db.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == accountId);

            if (account == null)
                return null;

            return new UserProfileDto
            {
                Id = account.Id,
                Username = account.Username,
                FullName = account.FullName,
                PhoneNumber = account.PhoneNumber,
                Email = account.Email,
                Role = account.Role,
                Status = account.Status
            };
        }

        public async Task<ProfileUpdateResultDto> UpdateProfileAsync(int accountId, string fullName, string? phone, string? email)
        {
            if (accountId <= 0)
            {
                return new ProfileUpdateResultDto { Success = false, Message = "Tài khoản không hợp lệ." };
            }

            string cleanFullName = fullName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanFullName))
            {
                return new ProfileUpdateResultDto { Success = false, Message = "Vui lòng nhập họ và tên" };
            }

            string? cleanEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            if (cleanEmail != null)
            {
                if (!MailAddress.TryCreate(cleanEmail, out var mailAddress) ||
                    !string.Equals(mailAddress.Address, cleanEmail, StringComparison.OrdinalIgnoreCase))
                {
                    return new ProfileUpdateResultDto { Success = false, Message = "Email không hợp lệ" };
                }
            }

            string? cleanPhone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
            if (cleanPhone != null && !Regex.IsMatch(cleanPhone, @"^\d{9,11}$"))
            {
                return new ProfileUpdateResultDto { Success = false, Message = "Số điện thoại không hợp lệ" };
            }

            try
            {
                var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == accountId);
                if (account == null)
                {
                    return new ProfileUpdateResultDto { Success = false, Message = "Không tìm thấy tài khoản." };
                }

                if (cleanEmail != null)
                {
                    string lowerEmail = cleanEmail.ToLower();
                    bool emailExists = await _db.Accounts.AnyAsync(a =>
                        a.Id != accountId && a.Email != null && a.Email.ToLower() == lowerEmail);
                    if (emailExists)
                    {
                        return new ProfileUpdateResultDto
                        {
                            Success = false,
                            Message = "Email này đã được sử dụng bởi tài khoản khác."
                        };
                    }
                }

                account.FullName = cleanFullName;
                account.PhoneNumber = cleanPhone;
                account.Email = cleanEmail;

                await _db.SaveChangesAsync();

                if (SessionManager.CurrentUser != null && SessionManager.CurrentUser.Id == account.Id)
                {
                    SessionManager.SetCurrentUser(
                        account.Id,
                        account.Username,
                        account.FullName,
                        account.Email,
                        account.PhoneNumber,
                        account.Role
                    );
                }

                if (UserSession.CurrentUserId == account.Id)
                {
                    UserSession.UpdateFullName(account.FullName);
                }

                LoggerService.Info("[PROFILE] Tài khoản [{Username}] đã cập nhật hồ sơ cá nhân.", account.Username);

                return new ProfileUpdateResultDto
                {
                    Success = true,
                    Message = "Cập nhật hồ sơ cá nhân thành công!",
                    Profile = new UserProfileDto
                    {
                        Id = account.Id,
                        Username = account.Username,
                        FullName = account.FullName,
                        PhoneNumber = account.PhoneNumber,
                        Email = account.Email,
                        Role = account.Role,
                        Status = account.Status
                    }
                };
            }
            catch (Exception ex)
            {
                LoggerService.Error(ex, "[PROFILE] Lỗi khi cập nhật hồ sơ cá nhân cho AccountId={AccountId}.", accountId);
                return new ProfileUpdateResultDto { Success = false, Message = $"Lỗi khi cập nhật hồ sơ: {ex.Message}" };
            }
        }
    }
}
