using Core.Helpers;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;

namespace QuanLyVanTai.Tests.BLL
{
    [Collection("UserSession")]
    public class AuthServiceTests
    {
        [Theory]
        [InlineData("", "Password123")]
        [InlineData("admin", "")]
        [InlineData("   ", "   ")]
        public async Task LoginAsync_EmptyInput_ReturnsFailure(string username, string password)
        {
            using var db = TestDbContextFactory.Create();
            var service = new AuthService(db);

            var result = await service.LoginAsync(new LoginRequestDto { Username = username, Password = password });

            Assert.False(result.Success);
            Assert.Contains("đầy đủ", result.Message);
        }

        [Fact]
        public async Task LoginAsync_NonExistentUser_ReturnsFailure()
        {
            using var db = TestDbContextFactory.Create();
            var service = new AuthService(db);

            var result = await service.LoginAsync(new LoginRequestDto
            {
                Username = "non_existent_user",
                Password = "Password123"
            });

            Assert.False(result.Success);
            Assert.Contains("không chính xác", result.Message);
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsSuccess()
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("Admin@123", salt);

            db.Accounts.Add(new Account
            {
                Username = "admin_test",
                FullName = "Admin Test User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.Manager,
                Status = "Active",
                FailedLoginAttempts = 2
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.LoginAsync(new LoginRequestDto
            {
                Username = "admin_test",
                Password = "Admin@123"
            });

            Assert.True(result.Success);
            Assert.NotNull(result.Account);
            Assert.Equal("admin_test", result.Account.Username);
            Assert.Equal(SystemRoles.Manager, result.Account.Role);

            // Failed login attempts should be reset to 0
            var account = await db.Accounts.FirstAsync(a => a.Username == "admin_test");
            Assert.Equal(0, account.FailedLoginAttempts);
        }

        [Fact]
        public async Task LoginAsync_WrongPassword_IncrementsFailedAttempts()
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("Admin@123", salt);

            db.Accounts.Add(new Account
            {
                Username = "staff_test",
                FullName = "Staff Test User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.TicketStaff,
                Status = "Active",
                FailedLoginAttempts = 0
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.LoginAsync(new LoginRequestDto
            {
                Username = "staff_test",
                Password = "WrongPassword!"
            });

            Assert.False(result.Success);
            Assert.Equal(4, result.RemainingAttempts);

            var account = await db.Accounts.FirstAsync(a => a.Username == "staff_test");
            Assert.Equal(1, account.FailedLoginAttempts);
        }

        [Fact]
        public async Task LoginAsync_FiveFailedAttempts_LocksAccount()
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("Admin@123", salt);

            db.Accounts.Add(new Account
            {
                Username = "user_to_lock",
                FullName = "User To Lock",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.Customer,
                Status = "Active",
                FailedLoginAttempts = 4 // Đã sai 4 lần
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            // Lần thứ 5 sai -> Khóa tài khoản
            var result = await service.LoginAsync(new LoginRequestDto
            {
                Username = "user_to_lock",
                Password = "WrongPasswordAgain!"
            });

            Assert.False(result.Success);
            Assert.True(result.IsLocked);
            Assert.Equal(5, result.LockoutRemainingMinutes);

            var account = await db.Accounts.FirstAsync(a => a.Username == "user_to_lock");
            Assert.Equal("Locked", account.Status);
            Assert.NotNull(account.LockoutEndTime);
            Assert.True(account.LockoutEndTime > DateTime.UtcNow);
        }

        [Fact]
        public async Task RegisterAsync_PasswordMismatch_ReturnsFailure()
        {
            using var db = TestDbContextFactory.Create();
            var service = new AuthService(db);

            var req = new RegisterRequestDto
            {
                Username = "new_user",
                Password = "Password123@",
                ConfirmPassword = "DifferentPassword123@"
            };

            var result = await service.RegisterAsync(req);

            Assert.False(result.Success);
            Assert.Contains("không trùng khớp", result.Message);
        }

        [Fact]
        public async Task RegisterAsync_DuplicateUsername_ReturnsFailure()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "existing_user",
                FullName = "Existing User",
                PasswordHash = "dummy",
                PasswordSalt = "dummy",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            string email = "existing_otp@test.com";
            var otpRes = await service.RequestRegistrationOtpAsync(email);
            Assert.True(otpRes.Success);
            var req = new RegisterRequestDto
            {
                Username = "existing_user",
                Password = "Password123@",
                ConfirmPassword = "Password123@",
                Email = email,
                Otp = otpRes.GeneratedOtp
            };

            var result = await service.RegisterAsync(req);

            Assert.False(result.Success);
            Assert.Contains("đã được sử dụng", result.Message);
        }

        [Fact]
        public async Task RequestRegistrationOtpAsync_DuplicateUsername_ReturnsFailureWithoutEmailOrCooldown()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "taken_name",
                FullName = "Taken Name",
                Email = "taken_name@test.com",
                PasswordHash = "dummy",
                PasswordSalt = "dummy",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var email = new ToggleEmailService { Success = true };
            var service = new AuthService(db, email);
            string newEmail = "fresh_email@test.com";

            var dup = await service.RequestRegistrationOtpAsync(newEmail, "taken_name");
            Assert.False(dup.Success);
            Assert.Contains("Tên đăng nhập đã được sử dụng", dup.Message);
            Assert.Equal(0, dup.ResendAfterSeconds);
            Assert.Empty(email.Sent);

            // Không bị kẹt cooldown: đổi sang tên đăng nhập khác thì gửi mã được ngay
            var ok = await service.RequestRegistrationOtpAsync(newEmail, "free_name");
            Assert.True(ok.Success);
            Assert.Single(email.Sent);
        }

        [Fact]
        public async Task RegisterAsync_DuplicateUsername_KeepsOtpValidForRetryWithAnotherUsername()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "existing_user",
                FullName = "Existing User",
                PasswordHash = "dummy",
                PasswordSalt = "dummy",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            string emailNew = "retry_otp@test.com";
            var otpRes = await service.RequestRegistrationOtpAsync(emailNew, "free_user");
            Assert.True(otpRes.Success);

            RegisterRequestDto Build(string username) => new()
            {
                Username = username,
                FullName = "Retry User",
                Email = emailNew,
                PhoneNumber = "0901234567",
                Password = "Password123@",
                ConfirmPassword = "Password123@",
                Otp = otpRes.GeneratedOtp
            };

            var dup = await service.RegisterAsync(Build("existing_user"));
            Assert.False(dup.Success);
            Assert.Contains("Tên đăng nhập đã được sử dụng", dup.Message);

            // Đổi tên đăng nhập, dùng lại đúng mã OTP cũ -> thành công, không cần gửi mã mới
            var ok = await service.RegisterAsync(Build("free_user"));
            Assert.True(ok.Success);
            Assert.True(ok.CreatedAccountId > 0);

            // OTP đã bị tiêu thụ sau khi đăng ký thành công
            var reused = await service.RegisterAsync(Build("free_user_2"));
            Assert.False(reused.Success);
            Assert.Contains("không tồn tại hoặc đã bị hủy", reused.Message);
        }

        private sealed class ManualTimeProvider : TimeProvider
        {
            public DateTime UtcNowValue { get; set; } = new DateTime(2026, 12, 19, 8, 0, 0, DateTimeKind.Utc);
            public override DateTimeOffset GetUtcNow() => new DateTimeOffset(UtcNowValue);
        }

        [Fact]
        public async Task RequestRegistrationOtpAsync_InvalidOrExistingEmail_ReturnsFailure()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "taken_email_user",
                FullName = "Taken Email",
                Email = "taken@test.com",
                PasswordHash = "dummy",
                PasswordSalt = "dummy",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var invalid = await service.RequestRegistrationOtpAsync("khong-phai-email");
            Assert.False(invalid.Success);
            Assert.Contains("không hợp lệ", invalid.Message);

            var existing = await service.RequestRegistrationOtpAsync("taken@test.com");
            Assert.False(existing.Success);
            Assert.Contains("đã được đăng ký", existing.Message);
        }

        [Fact]
        public async Task RequestRegistrationOtpAsync_CooldownOneMinute_BlocksResendUntilPassed()
        {
            using var db = TestDbContextFactory.Create();
            var time = new ManualTimeProvider();
            var service = new AuthService(db, timeProvider: time);
            string email = "cooldown_reg@test.com";

            var first = await service.RequestRegistrationOtpAsync(email);
            Assert.True(first.Success);
            Assert.Equal(60, first.ResendAfterSeconds);
            Assert.False(string.IsNullOrWhiteSpace(first.GeneratedOtp));

            time.UtcNowValue = time.UtcNowValue.AddSeconds(30);
            var tooSoon = await service.RequestRegistrationOtpAsync(email);
            Assert.False(tooSoon.Success);
            Assert.InRange(tooSoon.ResendAfterSeconds, 1, 30);
            Assert.Contains("đợi", tooSoon.Message);

            time.UtcNowValue = time.UtcNowValue.AddSeconds(31);
            var second = await service.RequestRegistrationOtpAsync(email);
            Assert.True(second.Success);
        }

        [Fact]
        public async Task RegisterAsync_ValidOtp_CreatesAccount_AndWrongOtpFiveTimesInvalidates()
        {
            using var db = TestDbContextFactory.Create();
            var service = new AuthService(db);

            string emailExhaust = "exhaust_otp@test.com";
            var otpRes = await service.RequestRegistrationOtpAsync(emailExhaust);
            Assert.True(otpRes.Success);

            RegisterRequestDto Build(string username, string email, string otp) => new()
            {
                Username = username,
                FullName = "Test User",
                Email = email,
                PhoneNumber = "0901234567",
                Password = "Password123@",
                ConfirmPassword = "Password123@",
                Otp = otp
            };

            // Sai OTP 5 lần -> mã bị hủy
            for (int i = 1; i <= 5; i++)
            {
                var wrong = await service.RegisterAsync(Build("exhaust_user", emailExhaust, "000000"));
                Assert.False(wrong.Success);
                Assert.Contains("OTP", wrong.Message);
            }

            var validAfterExhaust = await service.RegisterAsync(Build("exhaust_user", emailExhaust, otpRes.GeneratedOtp!));
            Assert.False(validAfterExhaust.Success);
            Assert.Contains("không tồn tại hoặc đã bị hủy", validAfterExhaust.Message);

            // Gửi lại và đăng ký đúng
            var second = await service.RequestRegistrationOtpAsync(emailExhaust);
            Assert.True(second.Success);
            var ok = await service.RegisterAsync(Build("exhaust_user", emailExhaust, second.GeneratedOtp!));
            Assert.True(ok.Success);
            Assert.True(ok.CreatedAccountId > 0);
        }

        [Fact]
        public async Task RegisterAsync_ExpiredOtp_IsRejected()
        {
            using var db = TestDbContextFactory.Create();
            var time = new ManualTimeProvider();
            var service = new AuthService(db, timeProvider: time);
            string email = "expired_reg@test.com";

            var otpRes = await service.RequestRegistrationOtpAsync(email);
            Assert.True(otpRes.Success);

            time.UtcNowValue = time.UtcNowValue.AddMinutes(5).AddSeconds(1);
            var result = await service.RegisterAsync(new RegisterRequestDto
            {
                Username = "expired_user",
                FullName = "Expired OTP",
                Email = email,
                PhoneNumber = "0907654321",
                Password = "Password123@",
                ConfirmPassword = "Password123@",
                Otp = otpRes.GeneratedOtp
            });

            Assert.False(result.Success);
            Assert.Contains("hết hạn", result.Message);
        }

        [Fact]
        public async Task PasswordResetOtp_ExpiresAfterFiveMinutes_AndCooldownIsOneMinute()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "forgot_otp_user",
                FullName = "Forgot OTP",
                Email = "forgot_otp@test.com",
                PasswordHash = "old",
                PasswordSalt = "salt",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var time = new ManualTimeProvider();
            var service = new AuthService(db, timeProvider: time);

            var first = await service.RequestPasswordResetOtpAsync("forgot_otp@test.com");
            Assert.True(first.Success);
            Assert.Equal(60, first.ResendAfterSeconds);

            var saved = await db.Accounts.FirstAsync(a => a.Username == "forgot_otp_user");
            Assert.NotNull(saved.ResetTokenExpiry);
            Assert.True(saved.ResetTokenExpiry <= time.UtcNowValue.AddMinutes(5));
            Assert.True(saved.ResetTokenExpiry > time.UtcNowValue.AddMinutes(4).AddSeconds(50));

            time.UtcNowValue = time.UtcNowValue.AddSeconds(40);
            var tooSoon = await service.RequestPasswordResetOtpAsync("forgot_otp@test.com");
            Assert.False(tooSoon.Success);
            Assert.InRange(tooSoon.ResendAfterSeconds, 1, 20);

            time.UtcNowValue = time.UtcNowValue.AddSeconds(21);
            var second = await service.RequestPasswordResetOtpAsync("forgot_otp@test.com");
            Assert.True(second.Success);

            time.UtcNowValue = time.UtcNowValue.AddMinutes(5).AddSeconds(1);
            var verifyExpired = await service.VerifyPasswordResetOtpAsync("forgot_otp@test.com", second.GeneratedOtp!);
            Assert.False(verifyExpired.Success);
            Assert.Contains("hết hạn", verifyExpired.Message);
        }

        [Fact]
        public async Task VerifyPasswordResetOtpAsync_CorrectOtp_AllowsResetPassword()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "verify_otp_user",
                FullName = "Verify OTP",
                Email = "verify_otp@test.com",
                PasswordHash = "old",
                PasswordSalt = "salt",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var otpRes = await service.RequestPasswordResetOtpAsync("verify_otp@test.com");
            Assert.True(otpRes.Success);

            var wrong = await service.VerifyPasswordResetOtpAsync("verify_otp@test.com", "000000");
            Assert.False(wrong.Success);
            Assert.Equal(4, wrong.RemainingOtpAttempts);

            var verified = await service.VerifyPasswordResetOtpAsync("verify_otp@test.com", otpRes.GeneratedOtp!);
            Assert.True(verified.Success);

            // OTP chưa bị tiêu hao sau bước xác minh -> đặt mật khẩu mới thành công
            var reset = await service.ResetPasswordWithOtpAsync("verify_otp@test.com", otpRes.GeneratedOtp!, "NewPass@123");
            Assert.True(reset.Success);

            var login = await service.LoginAsync(new LoginRequestDto { Username = "verify_otp_user", Password = "NewPass@123" });
            Assert.True(login.Success);
        }

        private sealed class ToggleEmailService : IEmailService
        {
            public bool Success { get; set; } = true;
            public List<EmailMessageDto> Sent { get; } = new();

            public Task<EmailSendResultDto> SendEmailAsync(EmailMessageDto message, CancellationToken cancellationToken = default)
            {
                Sent.Add(message);
                return Task.FromResult(new EmailSendResultDto
                {
                    Success = Success,
                    MessageId = Success ? "ok-id" : null,
                    ErrorMessage = Success ? null : "SMTP simulation failed"
                });
            }

            public Task<EmailSendResultDto> SendTicketEmailAsync(
                string toEmail,
                string customerName,
                List<TicketReceiptDto> tickets,
                byte[]? pdfAttachment = null,
                CancellationToken cancellationToken = default)
                => Task.FromResult(new EmailSendResultDto { Success = Success });
        }

        [Fact]
        public async Task RequestRegistrationOtpAsync_EmailSendFails_ReturnsErrorAndAllowsImmediateRetry()
        {
            using var db = TestDbContextFactory.Create();
            var email = new ToggleEmailService { Success = false };
            var service = new AuthService(db, email);

            var failed = await service.RequestRegistrationOtpAsync("mail_fail@test.com");

            Assert.False(failed.Success);
            Assert.Contains("Không gửi được email xác thực", failed.Message);
            Assert.Equal(0, failed.ResendAfterSeconds);
            Assert.Single(email.Sent);

            // Không được tự báo đã gửi OTP: không thể đăng ký khi chưa nhận được mã
            var register = await service.RegisterAsync(new RegisterRequestDto
            {
                Username = "mail_fail_user",
                FullName = "Mail Fail",
                Email = "mail_fail@test.com",
                PhoneNumber = "0901234567",
                Password = "Password123@",
                ConfirmPassword = "Password123@",
                Otp = "123456"
            });
            Assert.False(register.Success);

            // Gửi lại ngay lập tức được (không bị kẹt cooldown 60s) khi email hoạt động trở lại
            email.Success = true;
            var retry = await service.RequestRegistrationOtpAsync("mail_fail@test.com");
            Assert.True(retry.Success);
            Assert.Equal(60, retry.ResendAfterSeconds);
            Assert.False(string.IsNullOrWhiteSpace(retry.GeneratedOtp));
        }

        [Fact]
        public async Task RequestPasswordResetOtpAsync_EmailSendFails_ReturnsErrorAndClearsResetToken()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(new Account
            {
                Username = "forgot_mail_fail",
                FullName = "Forgot Mail Fail",
                Email = "forgot_mail_fail@test.com",
                PhoneNumber = "0901234567",
                PasswordHash = "old",
                PasswordSalt = "salt",
                Role = SystemRoles.Customer,
                Status = "Active"
            });
            await db.SaveChangesAsync();

            var email = new ToggleEmailService { Success = false };
            var service = new AuthService(db, email);

            var failed = await service.RequestPasswordResetOtpAsync("forgot_mail_fail@test.com");

            Assert.False(failed.Success);
            Assert.Contains("Không gửi được email OTP", failed.Message);
            Assert.Equal(0, failed.ResendAfterSeconds);
            Assert.False(failed.SmsSent);

            var saved = await db.Accounts.FirstAsync(a => a.Username == "forgot_mail_fail");
            Assert.Null(saved.ResetToken);
            Assert.Null(saved.ResetTokenExpiry);

            email.Success = true;
            var retry = await service.RequestPasswordResetOtpAsync("forgot_mail_fail@test.com");
            Assert.True(retry.Success);
            Assert.False(string.IsNullOrWhiteSpace(retry.GeneratedOtp));
        }

        [Fact]
        public async Task ChangePasswordAsync_ValidInput_UpdatesHashAndSaltAndPreservesRoleAndStatus()
        {
            using var db = TestDbContextFactory.Create();
            string oldSalt = SecurityHelper.GenerateSalt();
            string oldHash = SecurityHelper.HashPassword("OldPass@123", oldSalt);

            var account = new Account
            {
                Username = "change_pass_ok",
                FullName = "Admin Change Pass",
                Email = "admin_cp@vantai.com",
                PhoneNumber = "0901234567",
                PasswordHash = oldHash,
                PasswordSalt = oldSalt,
                Role = SystemRoles.Manager,
                Status = "Active",
                FailedLoginAttempts = 0
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.ChangePasswordAsync(account.Id, "OldPass@123", "NewPass@456");

            Assert.True(result.Success);

            var updated = await db.Accounts.FirstAsync(a => a.Id == account.Id);
            Assert.NotEqual(oldSalt, updated.PasswordSalt);
            Assert.NotEqual(oldHash, updated.PasswordHash);
            Assert.Equal(SystemRoles.Manager, updated.Role);
            Assert.Equal("Active", updated.Status);
            Assert.Equal("Admin Change Pass", updated.FullName);

            var loginOld = await service.LoginAsync(new LoginRequestDto { Username = "change_pass_ok", Password = "OldPass@123" });
            Assert.False(loginOld.Success);

            var loginNew = await service.LoginAsync(new LoginRequestDto { Username = "change_pass_ok", Password = "NewPass@456" });
            Assert.True(loginNew.Success);
        }

        [Fact]
        public async Task ChangePasswordAsync_WrongOldPassword_ReturnsFailureAndKeepsOldHash()
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("Correct@123", salt);

            var account = new Account
            {
                Username = "wrong_old_pass",
                FullName = "Customer User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.Customer,
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.ChangePasswordAsync(account.Id, "WrongOld@999", "NewPass@456");

            Assert.False(result.Success);
            Assert.True(result.IsOldPasswordIncorrect);
            Assert.Contains("Mật khẩu hiện tại không đúng", result.Message);

            var unchanged = await db.Accounts.FirstAsync(a => a.Id == account.Id);
            Assert.Equal(hash, unchanged.PasswordHash);
            Assert.Equal(salt, unchanged.PasswordSalt);
        }

        [Theory]
        [InlineData("")]
        [InlineData("12345")]
        [InlineData("     ")]
        public async Task ChangePasswordAsync_InvalidNewPassword_ReturnsFailure(string invalidNewPassword)
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("Current@123", salt);

            var account = new Account
            {
                Username = "invalid_new_pass",
                FullName = "Test User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.Customer,
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.ChangePasswordAsync(account.Id, "Current@123", invalidNewPassword);

            Assert.False(result.Success);
            Assert.Contains("6 ký tự", result.Message);

            var unchanged = await db.Accounts.FirstAsync(a => a.Id == account.Id);
            Assert.Equal(hash, unchanged.PasswordHash);
        }

        [Fact]
        public async Task ChangePasswordAsync_SameAsOldPassword_ReturnsFailure()
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("SamePass@123", salt);

            var account = new Account
            {
                Username = "same_pass_user",
                FullName = "Same Pass User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.Customer,
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.ChangePasswordAsync(account.Id, "SamePass@123", "SamePass@123");

            Assert.False(result.Success);
            Assert.Contains("khác mật khẩu hiện tại", result.Message);
        }

        [Fact]
        public async Task ChangePasswordAsync_ResetsFailedAttemptsAndLockoutWithoutChangingRoleOrStatus()
        {
            using var db = TestDbContextFactory.Create();
            string salt = SecurityHelper.GenerateSalt();
            string hash = SecurityHelper.HashPassword("Current@123", salt);

            var account = new Account
            {
                Username = "lockout_reset_user",
                FullName = "Lockout Reset User",
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = SystemRoles.TicketStaff,
                Status = "Locked",
                FailedLoginAttempts = 4,
                LockoutEndTime = DateTime.UtcNow.AddMinutes(5)
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.ChangePasswordAsync(account.Id, "Current@123", "NewValid@789");

            Assert.True(result.Success);

            var updated = await db.Accounts.FirstAsync(a => a.Id == account.Id);
            Assert.Equal(0, updated.FailedLoginAttempts);
            Assert.Null(updated.LockoutEndTime);
            Assert.Equal(SystemRoles.TicketStaff, updated.Role);
            Assert.Equal("Locked", updated.Status);
        }

        [Fact]
        public async Task UpdateProfileAsync_ValidData_UpdatesOnlyProfileFieldsAndPreservesRoleStatus()
        {
            using var db = TestDbContextFactory.Create();
            var account = new Account
            {
                Username = "profile_user",
                FullName = "Old Name",
                Email = "old@vantai.com",
                PhoneNumber = "0900000001",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                Role = SystemRoles.Customer,
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.UpdateProfileAsync(account.Id, "  Nguyễn Văn Mới  ", "0912345678", "new@vantai.com");

            Assert.True(result.Success);
            var updated = await db.Accounts.FirstAsync(a => a.Id == account.Id);
            Assert.Equal("Nguyễn Văn Mới", updated.FullName);
            Assert.Equal("0912345678", updated.PhoneNumber);
            Assert.Equal("new@vantai.com", updated.Email);
            Assert.Equal(SystemRoles.Customer, updated.Role);
            Assert.Equal("Active", updated.Status);
        }

        [Fact]
        public async Task UpdateProfileAsync_EmptyEmailAndPhone_Succeeds()
        {
            using var db = TestDbContextFactory.Create();
            var account = new Account
            {
                Username = "profile_optional",
                FullName = "Old Name",
                Email = "old@vantai.com",
                PhoneNumber = "0900000001",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                Role = SystemRoles.Manager,
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.UpdateProfileAsync(account.Id, "Tên Mới", "", "   ");

            Assert.True(result.Success);
            var updated = await db.Accounts.FirstAsync(a => a.Id == account.Id);
            Assert.Equal("Tên Mới", updated.FullName);
            Assert.Null(updated.PhoneNumber);
            Assert.Null(updated.Email);
        }

        [Theory]
        [InlineData("", "0912345678", "a@b.com", "Vui lòng nhập họ và tên")]
        [InlineData("Nguyễn A", "0912345678", "abc", "Email không hợp lệ")]
        [InlineData("Nguyễn A", "01234567", "a@b.com", "Số điện thoại không hợp lệ")]
        [InlineData("Nguyễn A", "012345678901", "a@b.com", "Số điện thoại không hợp lệ")]
        public async Task UpdateProfileAsync_InvalidInputs_ReturnsFailure(string fullName, string phone, string email, string expectedMessage)
        {
            using var db = TestDbContextFactory.Create();
            var account = new Account
            {
                Username = "profile_invalid",
                FullName = "Original Name",
                PasswordHash = "hash",
                PasswordSalt = "salt",
                Role = SystemRoles.Customer,
                Status = "Active"
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            var service = new AuthService(db);
            var result = await service.UpdateProfileAsync(account.Id, fullName, phone, email);

            Assert.False(result.Success);
            Assert.Equal(expectedMessage, result.Message);
        }
    }
}
