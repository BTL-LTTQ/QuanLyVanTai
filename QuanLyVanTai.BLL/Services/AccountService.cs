using Core.Helpers;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    public class AccountFilterCriteria
    {
        public string? Keyword { get; set; }
        public string? Role { get; set; }
        public string? Status { get; set; }
    }

    public class AccountService
    {
        private readonly AppDbContext? _injectedContext;

        public AccountService() { }

        public AccountService(AppDbContext context)
        {
            _injectedContext = context;
        }

        // Không lưu context dưới dạng field khi chạy thật — mỗi operation tạo mới để tránh concurrent
        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        private static readonly string[] ValidStatuses = ["Active", "Locked"];

        public async Task<List<Account>> GetAllAccountsAsync()
        {
            var db = CreateContext();
            try
            {
                return await db.Accounts
                    .AsNoTracking()
                    .OrderByDescending(a => a.Id)
                    .ToListAsync();
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        public async Task<List<Account>> SearchAndFilterAccountsAsync(AccountFilterCriteria criteria)
        {
            var db = CreateContext();
            try
            {
                var query = db.Accounts.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(criteria.Keyword))
                {
                    string kw = criteria.Keyword.Trim().ToLower();
                    query = query.Where(a =>
                        a.Username.ToLower().Contains(kw) ||
                        a.FullName.ToLower().Contains(kw) ||
                        (a.Email != null && a.Email.ToLower().Contains(kw)) ||
                        (a.PhoneNumber != null && a.PhoneNumber.Contains(kw)));
                }

                if (!string.IsNullOrWhiteSpace(criteria.Role) && criteria.Role != "Tất cả")
                {
                    query = query.Where(a => a.Role == criteria.Role);
                }

                if (!string.IsNullOrWhiteSpace(criteria.Status) && criteria.Status != "Tất cả")
                {
                    query = query.Where(a => a.Status == criteria.Status);
                }

                return await query.OrderByDescending(a => a.Id).ToListAsync();
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        public async Task<(bool Success, string Message, Account? Account)> CreateAccountAsync(
            Account account, string plainPassword)
        {
            string username = (account.Username ?? string.Empty).Trim();
            string fullName = (account.FullName ?? string.Empty).Trim();
            string? email = string.IsNullOrWhiteSpace(account.Email) ? null : account.Email.Trim();
            string? phone = string.IsNullOrWhiteSpace(account.PhoneNumber) ? null : account.PhoneNumber.Trim();
            string role = string.IsNullOrWhiteSpace(account.Role) ? SystemRoles.TicketStaff : account.Role.Trim();

            if (string.IsNullOrWhiteSpace(username))
                return (false, "Tên đăng nhập không được để trống!", null);

            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Họ và tên không được để trống!", null);

            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
                return (false, "Mật khẩu phải có ít nhất 6 ký tự!", null);

            if (!SystemRoles.AllRoles.Contains(role))
                return (false, $"Vai trò '{role}' không hợp lệ! Chỉ chấp nhận: {string.Join(", ", SystemRoles.AllRoles)}.", null);

            var db = CreateContext();
            try
            {
                string lowerUsername = username.ToLower();
                bool usernameExists = await db.Accounts
                    .IgnoreQueryFilters()
                    .AnyAsync(a => a.Username.ToLower() == lowerUsername);
                if (usernameExists)
                    return (false, $"Tên đăng nhập '{username}' đã tồn tại!", null);

                if (email != null)
                {
                    string lowerEmail = email.ToLower();
                    bool emailExists = await db.Accounts
                        .IgnoreQueryFilters()
                        .AnyAsync(a => a.Email != null && a.Email.ToLower() == lowerEmail);
                    if (emailExists)
                        return (false, $"Email '{email}' đã được sử dụng!", null);
                }

                string salt = SecurityHelper.GenerateSalt();
                account.Username = username;
                account.FullName = fullName;
                account.Email = email;
                account.PhoneNumber = phone;
                account.Role = role;
                account.PasswordSalt = salt;
                account.PasswordHash = SecurityHelper.HashPassword(plainPassword, salt);
                account.Status = ValidStatuses.Contains(account.Status) ? account.Status : "Active";
                account.FailedLoginAttempts = 0;
                account.LockoutEndTime = null;

                db.Accounts.Add(account);
                await db.SaveChangesAsync();
                return (true, $"Thêm tài khoản [{account.Username}] thành công!", account);
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        public async Task<(bool Success, string Message)> UpdateAccountAsync(Account account)
        {
            string username = (account.Username ?? string.Empty).Trim();
            string fullName = (account.FullName ?? string.Empty).Trim();
            string? email = string.IsNullOrWhiteSpace(account.Email) ? null : account.Email.Trim();
            string? phone = string.IsNullOrWhiteSpace(account.PhoneNumber) ? null : account.PhoneNumber.Trim();
            string role = (account.Role ?? string.Empty).Trim();
            string status = (account.Status ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(username))
                return (false, "Tên đăng nhập không được để trống!");

            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Họ và tên không được để trống!");

            if (!SystemRoles.AllRoles.Contains(role))
                return (false, $"Vai trò '{role}' không hợp lệ! Chỉ chấp nhận: {string.Join(", ", SystemRoles.AllRoles)}.");

            if (!ValidStatuses.Contains(status))
                return (false, $"Trạng thái '{status}' không hợp lệ! Chỉ chấp nhận: {string.Join(", ", ValidStatuses)}.");

            var db = CreateContext();
            try
            {
                var existing = await db.Accounts.FindAsync(account.Id);
                if (existing == null)
                    return (false, "Không tìm thấy tài khoản cần cập nhật!");

                // Không cho tự khóa hoặc tự hạ quyền chính tài khoản đang đăng nhập
                if (account.Id == UserSession.CurrentUserId)
                {
                    if (status == "Locked")
                        return (false, "Không thể tự khóa tài khoản đang đăng nhập của chính bạn!");

                    if (existing.Role == SystemRoles.Manager && role != SystemRoles.Manager)
                        return (false, "Không thể tự hạ quyền Quản lý của chính bạn!");
                }

                // Bảo vệ luôn còn ít nhất 1 Quản lý đang hoạt động
                if (existing.Role == SystemRoles.Manager && existing.Status == "Active" &&
                    (role != SystemRoles.Manager || status == "Locked"))
                {
                    bool hasOtherActiveManager = await db.Accounts
                        .AnyAsync(a => a.Id != existing.Id && a.Role == SystemRoles.Manager && a.Status == "Active");
                    if (!hasOtherActiveManager)
                        return (false, "Không thể khóa hoặc hạ quyền Quản lý đang hoạt động duy nhất của hệ thống!");
                }

                string lowerUsername = username.ToLower();
                bool usernameConflict = await db.Accounts
                    .IgnoreQueryFilters()
                    .AnyAsync(a => a.Username.ToLower() == lowerUsername && a.Id != account.Id);
                if (usernameConflict)
                    return (false, $"Tên đăng nhập '{username}' đã tồn tại!");

                if (email != null)
                {
                    string lowerEmail = email.ToLower();
                    bool emailConflict = await db.Accounts
                        .IgnoreQueryFilters()
                        .AnyAsync(a => a.Email != null && a.Email.ToLower() == lowerEmail && a.Id != account.Id);
                    if (emailConflict)
                        return (false, $"Email '{email}' đã được sử dụng bởi tài khoản khác!");
                }

                bool wasLocked = existing.Status == "Locked";
                string oldRole = existing.Role;

                existing.Username = username;
                existing.FullName = fullName;
                existing.Email = email;
                existing.PhoneNumber = phone;
                existing.Role = role;
                existing.Status = status;

                // Mở khóa thủ công -> xóa LockoutEndTime & reset số lần sai để đăng nhập được ngay
                if (wasLocked && status == "Active")
                {
                    existing.LockoutEndTime = null;
                    existing.FailedLoginAttempts = 0;
                }

                await db.SaveChangesAsync();

                // Đồng bộ ngay phiên hiện tại nếu cập nhật chính tài khoản đang đăng nhập
                if (existing.Id == UserSession.CurrentUserId)
                {
                    SessionManager.SetCurrentUser(
                        existing.Id,
                        existing.Username,
                        existing.FullName,
                        existing.Email,
                        existing.PhoneNumber,
                        existing.Role);

                    if (!string.Equals(oldRole, existing.Role, StringComparison.Ordinal))
                    {
                        var permService = new PermissionService(db);
                        UserSession.Login(existing.Id, existing.Username, existing.FullName, existing.Role);
                        await permService.LoadPermissionsToUserSessionAsync(existing.Role);
                    }
                    else
                    {
                        UserSession.UpdateFullName(existing.FullName);
                    }
                }

                return (true, $"Cập nhật tài khoản [{existing.Username}] thành công!");
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        public async Task<(bool Success, string Message)> ResetPasswordAsync(int accountId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                return (false, "Mật khẩu mới phải có ít nhất 6 ký tự!");

            var db = CreateContext();
            try
            {
                var account = await db.Accounts.FindAsync(accountId);
                if (account == null)
                    return (false, "Không tìm thấy tài khoản!");

                string salt = SecurityHelper.GenerateSalt();
                account.PasswordSalt = salt;
                account.PasswordHash = SecurityHelper.HashPassword(newPassword, salt);
                account.FailedLoginAttempts = 0;
                account.LockoutEndTime = null;
                account.Status = "Active";

                await db.SaveChangesAsync();
                return (true, "Đặt lại mật khẩu thành công!");
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }

        public async Task<(bool Success, string Message)> DeleteAccountAsync(int accountId)
        {
            if (accountId == UserSession.CurrentUserId)
                return (false, "Không thể xóa tài khoản đang đăng nhập của chính bạn!");

            var db = CreateContext();
            try
            {
                var account = await db.Accounts
                    .FirstOrDefaultAsync(a => a.Id == accountId);

                if (account == null)
                    return (false, "Không tìm thấy tài khoản cần xóa!");

                if (account.Role == SystemRoles.Manager && account.Status == "Active")
                {
                    bool hasOtherActiveManager = await db.Accounts
                        .AnyAsync(a => a.Id != account.Id && a.Role == SystemRoles.Manager && a.Status == "Active");
                    if (!hasOtherActiveManager)
                        return (false, "Không thể xóa tài khoản Quản lý đang hoạt động duy nhất của hệ thống!");
                }

                // Đánh dấu xóa mềm trực tiếp (không gọi Remove) để tránh EF relationship fixup
                // tự gán Ticket.AccountId = null do DeleteBehavior.SetNull trước khi ApplyAuditAndSoftDelete chạy.
                account.IsDeleted = true;
                account.DeletedAt = DateTime.UtcNow;
                account.DeletedBy = UserSession.CurrentUsername;
                await db.SaveChangesAsync();
                return (true, $"Đã xóa mềm tài khoản [{account.Username}] thành công!");
            }
            finally
            {
                if (ShouldDisposeContext) await db.DisposeAsync();
            }
        }
    }
}
