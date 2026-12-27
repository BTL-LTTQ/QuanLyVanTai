using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.DAL.Repositories
{
    public class ScheduleRepository : BaseRepository<Schedule>, IScheduleRepository
    {
        // Các status được coi là "đang chiếm dụng" xe / tài xế
        // Delayed vẫn phải tính vì xe/tài xế vẫn đang trên đường, chưa về bến.
        private static readonly string[] ActiveStatuses = ["Scheduled", "InProgress", "Delayed"];

        public ScheduleRepository(AppDbContext db) : base(db) { }

        public async Task<Schedule?> GetByIdWithDetailsAsync(int id)
            => await _db.Schedules
                .Include(s => s.Route)
                .Include(s => s.Vehicle)
                .Include(s => s.DriverAssignments)
                    .ThenInclude(a => a.Driver)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<List<Schedule>> GetSchedulesAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            int? routeId,
            int? vehicleId)
        {
            return await BuildSchedulesQuery(from, to, status, routeId, vehicleId, null)
                .Include(s => s.Route)
                .Include(s => s.Vehicle)
                .Include(s => s.DriverAssignments)
                    .ThenInclude(a => a.Driver)
                .OrderBy(s => s.DepartureTime)
                .ToListAsync();
        }

        public async Task<(List<Schedule> Items, int TotalCount)> GetSchedulesPagedAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            string? keyword,
            int page,
            int pageSize,
            int? routeId = null,
            int? vehicleId = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var matchIds = await ResolveKeywordIdsAsync(from, to, status, keyword, routeId, vehicleId);
            if (matchIds is { Count: 0 })
                return ([], 0);

            var query = BuildSchedulesQuery(from, to, status, routeId, vehicleId, matchIds);
            int totalCount = matchIds?.Count ?? await query.CountAsync();
            if (totalCount == 0)
                return ([], 0);

            var items = await query
                .Include(s => s.Route)
                .Include(s => s.Vehicle)
                .Include(s => s.DriverAssignments)
                    .ThenInclude(a => a.Driver)
                .OrderBy(s => s.DepartureTime)
                .ThenBy(s => s.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Dictionary<string, int>> GetScheduleStatusCountsAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            int? routeId = null,
            int? vehicleId = null)
        {
            return await BuildSchedulesQuery(from, to, status, routeId, vehicleId, null)
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);
        }

        public async Task<int> GetScheduleRankAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            string? keyword,
            int scheduleId,
            int? routeId = null,
            int? vehicleId = null)
        {
            var matchIds = await ResolveKeywordIdsAsync(from, to, status, keyword, routeId, vehicleId);
            if (matchIds != null && !matchIds.Contains(scheduleId))
                return -1;

            var target = await _db.Schedules
                .AsNoTracking()
                .Where(s => s.Id == scheduleId)
                .Select(s => new { s.DepartureTime })
                .FirstOrDefaultAsync();
            if (target == null)
                return -1;

            var query = BuildSchedulesQuery(from, to, status, routeId, vehicleId, matchIds);
            if (matchIds == null && !await query.AnyAsync(s => s.Id == scheduleId))
                return -1;

            return await query.CountAsync(s =>
                s.DepartureTime < target.DepartureTime ||
                (s.DepartureTime == target.DepartureTime && s.Id < scheduleId));
        }

        /// <summary>
        /// Lọc từ khóa theo 2 pha: lấy danh sách Id khớp bằng UNION các nhánh (mã chuyến,
        /// tuyến, biển số, tài xế chính) rồi lọc Schedules theo Id. Tránh OR nhiều bảng
        /// làm SQL Server quét rất chậm trên tập lịch trình lớn.
        /// Trả về null nếu không có từ khóa.
        /// </summary>
        private async Task<List<int>?> ResolveKeywordIdsAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            string? keyword,
            int? routeId,
            int? vehicleId)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return null;

            keyword = keyword.Trim();
            var core = BuildSchedulesQuery(from, to, status, routeId, vehicleId, null);

            return await core.Where(s => s.ScheduleCode.Contains(keyword)).Select(s => s.Id)
                .Union(core.Where(s => s.Route.RouteCode.Contains(keyword) || s.Route.RouteName.Contains(keyword)).Select(s => s.Id))
                .Union(core.Where(s => s.Vehicle.LicensePlate.Contains(keyword)).Select(s => s.Id))
                .Union(core.Where(s => s.DriverAssignments.Any(a =>
                    a.Role == "Primary" &&
                    a.AssignmentStatus != "Cancelled" &&
                    a.Driver.FullName.Contains(keyword))).Select(s => s.Id))
                .ToListAsync();
        }

        private IQueryable<Schedule> BuildSchedulesQuery(
            DateTime? from,
            DateTime? to,
            string? status,
            int? routeId,
            int? vehicleId,
            ICollection<int>? ids)
        {
            var query = _db.Schedules
                .AsNoTracking()
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(s => s.DepartureTime >= from.Value);
            if (to.HasValue)
                query = query.Where(s => s.DepartureTime <= to.Value);
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);
            if (routeId.HasValue)
                query = query.Where(s => s.RouteId == routeId.Value);
            if (vehicleId.HasValue)
                query = query.Where(s => s.VehicleId == vehicleId.Value);
            if (ids != null)
                query = query.Where(s => ids.Contains(s.Id));

            return query;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Detect overlap: hai khoảng [A.Departure, A.Arrival) và [B.Departure, B.Arrival)
        /// chồng nhau khi A.Departure &lt; B.Arrival AND A.Arrival &gt; B.Departure.
        /// </remarks>
        public async Task<List<Schedule>> GetActiveSchedulesForVehicleAsync(
            int vehicleId,
            DateTime windowStart,
            DateTime windowEnd,
            int? excludeScheduleId = null)
            => await _db.Schedules
                .Include(s => s.Route)
                .Where(s =>
                    s.VehicleId == vehicleId &&
                    ActiveStatuses.Contains(s.Status) &&
                    s.DepartureTime < windowEnd &&
                    s.EstimatedArrivalTime > windowStart &&
                    (excludeScheduleId == null || s.Id != excludeScheduleId.Value))
                .AsNoTracking()
                .ToListAsync();

        /// <inheritdoc/>
        public async Task<List<Schedule>> GetActiveSchedulesForDriverAsync(
            int driverId,
            DateTime windowStart,
            DateTime windowEnd,
            int? excludeScheduleId = null)
            => await _db.Schedules
                .Include(s => s.Route)
                .Include(s => s.Vehicle)
                .Where(s =>
                    ActiveStatuses.Contains(s.Status) &&
                    s.DepartureTime < windowEnd &&
                    s.EstimatedArrivalTime > windowStart &&
                    (excludeScheduleId == null || s.Id != excludeScheduleId.Value) &&
                    s.DriverAssignments.Any(a =>
                        a.DriverId == driverId &&
                        a.AssignmentStatus != "Cancelled" &&
                        a.AssignmentStatus != "Replaced"))
                .AsNoTracking()
                .ToListAsync();

        public async Task<bool> IsScheduleCodeExistsAsync(string code, int? excludeId = null)
            => await _db.Schedules.AnyAsync(s =>
                s.ScheduleCode == code &&
                (excludeId == null || s.Id != excludeId.Value));
    }
}
