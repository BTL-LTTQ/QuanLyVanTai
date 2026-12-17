using QuanLyVanTai.BLL.DTOs;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Dịch vụ lưu và truy vấn lịch sử gửi thông báo (Email / SMS) trong cơ sở dữ liệu.
    /// </summary>
    public interface INotificationHistoryService
    {
        Task LogAsync(NotificationLogEntryDto entry, CancellationToken cancellationToken = default);
        Task<List<NotificationHistoryDto>> GetRecentAsync(int count = 50, string? channel = null, CancellationToken cancellationToken = default);
    }
}
