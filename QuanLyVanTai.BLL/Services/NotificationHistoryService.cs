using Core.Logging;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    public class NotificationHistoryService : INotificationHistoryService
    {
        private readonly AppDbContext? _injectedDb;
        private readonly Func<AppDbContext>? _dbFactory;

        public NotificationHistoryService(AppDbContext db)
        {
            _injectedDb = db ?? throw new ArgumentNullException(nameof(db));
        }

        public NotificationHistoryService(Func<AppDbContext>? dbFactory = null)
        {
            _dbFactory = dbFactory ?? (() => new AppDbContext());
        }

        public async Task LogAsync(NotificationLogEntryDto entry, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entry);

            var entity = new NotificationHistory
            {
                Channel = TrimMax(entry.Channel, 20) ?? "Email",
                Recipient = TrimMax(entry.Recipient, 150) ?? "(trống)",
                Subject = TrimMax(entry.Subject, 200),
                ContentSummary = TrimMax(entry.ContentSummary, 1000),
                Status = TrimMax(entry.Status, 20) ?? "Success",
                ErrorMessage = TrimMax(entry.ErrorMessage, 500),
                Provider = TrimMax(entry.Provider, 50),
                SentAt = entry.SentAt == default ? DateTime.UtcNow : entry.SentAt
            };

            try
            {
                if (_injectedDb != null)
                {
                    _injectedDb.NotificationHistories.Add(entity);
                    await _injectedDb.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    return;
                }

                await using var db = _dbFactory!();
                db.NotificationHistories.Add(entity);
                await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                LoggerService.Warning("[NotificationHistoryService] Không thể ghi lịch sử thông báo vào DB: {Msg}", ex.Message);
            }
        }

        public async Task<List<NotificationHistoryDto>> GetRecentAsync(
            int count = 50,
            string? channel = null,
            CancellationToken cancellationToken = default)
        {
            int take = Math.Clamp(count, 1, 500);

            if (_injectedDb != null)
            {
                return await QueryRecent(_injectedDb, take, channel, cancellationToken).ConfigureAwait(false);
            }

            await using var db = _dbFactory!();
            return await QueryRecent(db, take, channel, cancellationToken).ConfigureAwait(false);
        }

        private static async Task<List<NotificationHistoryDto>> QueryRecent(
            AppDbContext db,
            int take,
            string? channel,
            CancellationToken cancellationToken)
        {
            var query = db.NotificationHistories.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(channel))
            {
                query = query.Where(n => n.Channel == channel.Trim());
            }

            return await query
                .OrderByDescending(n => n.SentAt)
                .ThenByDescending(n => n.Id)
                .Take(take)
                .Select(n => new NotificationHistoryDto
                {
                    Id = n.Id,
                    Channel = n.Channel,
                    Recipient = n.Recipient,
                    Subject = n.Subject,
                    ContentSummary = n.ContentSummary,
                    Status = n.Status,
                    ErrorMessage = n.ErrorMessage,
                    Provider = n.Provider,
                    SentAt = n.SentAt
                })
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        private static string? TrimMax(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            string trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
        }
    }
}
