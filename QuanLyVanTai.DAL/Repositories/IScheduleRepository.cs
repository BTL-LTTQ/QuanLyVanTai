using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.DAL.Repositories
{
    public interface IScheduleRepository : IRepository<Schedule>
    {
        /// <summary>Lấy chuyến kèm Route, Vehicle và danh sách phân công tài xế.</summary>
        Task<Schedule?> GetByIdWithDetailsAsync(int id);

        /// <summary>Lấy danh sách chuyến có lọc theo khoảng ngày và trạng thái.</summary>
        Task<List<Schedule>> GetSchedulesAsync(
            DateTime? from = null,
            DateTime? to = null,
            string? status = null,
            int? routeId = null,
            int? vehicleId = null);

        /// <summary>
        /// Lấy 1 trang chuyến (sắp theo DepartureTime, Id) kèm Route/Vehicle/tài xế,
        /// lọc theo khoảng ngày, trạng thái và từ khóa; trả về cả tổng số dòng khớp.
        /// </summary>
        Task<(List<Schedule> Items, int TotalCount)> GetSchedulesPagedAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            string? keyword,
            int page,
            int pageSize,
            int? routeId = null,
            int? vehicleId = null);

        /// <summary>Đếm số chuyến theo trạng thái trong bộ lọc (khoảng ngày + trạng thái + tuyến/xe).</summary>
        Task<Dictionary<string, int>> GetScheduleStatusCountsAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            int? routeId = null,
            int? vehicleId = null);

        /// <summary>
        /// Vị trí (0-based) của chuyến trong danh sách đã lọc &amp; sắp xếp; -1 nếu không nằm trong danh sách.
        /// Dùng để mở đúng trang chứa chuyến sau khi thêm/sửa.
        /// </summary>
        Task<int> GetScheduleRankAsync(
            DateTime? from,
            DateTime? to,
            string? status,
            string? keyword,
            int scheduleId,
            int? routeId = null,
            int? vehicleId = null);

        /// <summary>
        /// Lấy các chuyến của xe trong khoảng [windowStart, windowEnd) có status ACTIVE
        /// (Scheduled | InProgress) — dùng để detect vehicle conflict.
        /// Loại trừ <paramref name="excludeScheduleId"/> khi update.
        /// </summary>
        Task<List<Schedule>> GetActiveSchedulesForVehicleAsync(
            int vehicleId,
            DateTime windowStart,
            DateTime windowEnd,
            int? excludeScheduleId = null);

        /// <summary>
        /// Lấy các chuyến mà tài xế được phân công trong khoảng thời gian,
        /// bao gồm thông tin Route để tạo message lỗi chi tiết.
        /// Loại trừ <paramref name="excludeScheduleId"/> khi update.
        /// </summary>
        Task<List<Schedule>> GetActiveSchedulesForDriverAsync(
            int driverId,
            DateTime windowStart,
            DateTime windowEnd,
            int? excludeScheduleId = null);

        Task<bool> IsScheduleCodeExistsAsync(string code, int? excludeId = null);
    }
}
