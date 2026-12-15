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
            var req = new RegisterRequestDto
            {
                Username = "existing_user",
                Password = "Password123@",
                ConfirmPassword = "Password123@"
            };

            var result = await service.RegisterAsync(req);

            Assert.False(result.Success);
            Assert.Contains("đã được sử dụng", result.Message);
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
