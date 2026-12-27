using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyVanTai.BLL.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly Func<AppDbContext> _contextFactory;

        public DashboardService() : this(() => new AppDbContext()) { }

        public DashboardService(Func<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        private AppDbContext CreateContext() => _contextFactory();

        /// <summary>
        /// Chuẩn hóa khoảng ngày tùy chọn: cắt phần giờ về đầu ngày và tự động hoán đổi nếu fromDate &gt; toDate
        /// để toàn bộ hàm thống kê trong DashboardService luôn đồng nhất kết quả.
        /// </summary>
        private static (DateTime? StartDate, DateTime? EndDate) NormalizeOptionalRange(DateTime? fromDate, DateTime? toDate)
        {
            DateTime? start = fromDate?.Date;
            DateTime? end = toDate?.Date;

            if (start.HasValue && end.HasValue && start.Value > end.Value)
            {
                (start, end) = (end, start);
            }

            return (start, end);
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            using var db = CreateContext();
            var (start, endDate) = NormalizeOptionalRange(fromDate, toDate);

            var query = db.Tickets
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.TicketStatus != "Cancelled" && t.PaymentStatus == "Paid");

            if (start.HasValue)
            {
                query = query.Where(t => t.DepartureTime >= start.Value);
            }

            if (endDate.HasValue)
            {
                var end = endDate.Value.AddDays(1).AddTicks(-1);
                query = query.Where(t => t.DepartureTime <= end);
            }

            decimal totalRevenue = await query.SumAsync(t => (decimal?)t.Price) ?? 0m;
            int totalTickets = await query.CountAsync();

            int activeRoutes = await db.Routes
                .AsNoTracking()
                .CountAsync(r => !r.IsDeleted && r.Status == "Active");

            int activeVehicles = await db.Vehicles
                .AsNoTracking()
                .CountAsync(v => !v.IsDeleted && v.Status != "Maintenance");

            var todayStart = DateTime.Today;
            var todayEnd = todayStart.AddDays(1).AddTicks(-1);

            var todayQuery = db.Tickets
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.TicketStatus != "Cancelled" && t.PaymentStatus == "Paid" &&
                            t.DepartureTime >= todayStart && t.DepartureTime <= todayEnd);

            decimal todayRevenue = await todayQuery.SumAsync(t => (decimal?)t.Price) ?? 0m;
            int todayTickets = await todayQuery.CountAsync();

            return new DashboardSummaryDto
            {
                TotalRevenue = totalRevenue,
                TotalTickets = totalTickets,
                ActiveRoutes = activeRoutes,
                ActiveVehicles = activeVehicles,
                TodayRevenue = todayRevenue,
                TodayTickets = todayTickets
            };
        }

        public async Task<List<RevenueByDateDto>> GetRevenueByDateAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            using var db = CreateContext();

            DateTime startDate;
            DateTime endDate;
            if (fromDate.HasValue && toDate.HasValue)
            {
                var normalized = NormalizeOptionalRange(fromDate, toDate);
                startDate = normalized.StartDate!.Value;
                endDate = normalized.EndDate!.Value;
            }
            else
            {
                endDate = toDate?.Date ?? DateTime.Today;
                startDate = fromDate?.Date ?? endDate.AddDays(-6);
                if (startDate > endDate)
                {
                    (startDate, endDate) = (endDate, startDate);
                }
            }

            var filterEnd = endDate.AddDays(1).AddTicks(-1);

            var tickets = await db.Tickets
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.TicketStatus != "Cancelled" && t.PaymentStatus == "Paid" &&
                            t.DepartureTime >= startDate && t.DepartureTime <= filterEnd)
                .Select(t => new { t.DepartureTime, t.Price })
                .ToListAsync();

            var ticketGroups = tickets
                .GroupBy(t => t.DepartureTime.Date)
                .ToDictionary(
                    g => g.Key,
                    g => new { Revenue = g.Sum(x => x.Price), Count = g.Count() }
                );

            bool includeYearInLabel = startDate.Year != endDate.Year && (endDate - startDate).TotalDays > 60;
            string labelFormat = includeYearInLabel ? "dd/MM/yy" : "dd/MM";

            var result = new List<RevenueByDateDto>();
            for (var cur = startDate; cur <= endDate; cur = cur.AddDays(1))
            {
                ticketGroups.TryGetValue(cur, out var data);
                result.Add(new RevenueByDateDto
                {
                    Date = cur,
                    DateLabel = cur.ToString(labelFormat),
                    Revenue = data?.Revenue ?? 0m,
                    TicketCount = data?.Count ?? 0
                });
            }

            return result;
        }

        public async Task<List<RevenueByRouteDto>> GetRevenueByRouteAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            using var db = CreateContext();
            var (start, endDate) = NormalizeOptionalRange(fromDate, toDate);

            var query = db.Tickets
                .Include(t => t.Route)
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.TicketStatus != "Cancelled" && t.PaymentStatus == "Paid");

            if (start.HasValue)
            {
                query = query.Where(t => t.DepartureTime >= start.Value);
            }

            if (endDate.HasValue)
            {
                var end = endDate.Value.AddDays(1).AddTicks(-1);
                query = query.Where(t => t.DepartureTime <= end);
            }

            var tickets = await query
                .Select(t => new
                {
                    t.RouteId,
                    RouteCode = t.Route != null ? t.Route.RouteCode : "N/A",
                    RouteName = t.Route != null ? t.Route.RouteName : "Tuyến không xác định",
                    t.Price
                })
                .ToListAsync();

            decimal totalRevenue = tickets.Sum(t => t.Price);

            var grouped = tickets
                .GroupBy(t => new { t.RouteId, t.RouteCode, t.RouteName })
                .Select(g =>
                {
                    decimal rev = g.Sum(x => x.Price);
                    return new RevenueByRouteDto
                    {
                        RouteId = g.Key.RouteId,
                        RouteCode = g.Key.RouteCode,
                        RouteName = g.Key.RouteName,
                        Revenue = rev,
                        TicketCount = g.Count(),
                        Percentage = totalRevenue > 0 ? (double)Math.Round((rev / totalRevenue) * 100m, 1) : 0
                    };
                })
                .OrderByDescending(r => r.Revenue)
                .ThenBy(r => r.RouteCode)
                .ToList();

            // Nếu không có vé nào theo tuyến trong khoảng chọn, lấy tối đa 5 tuyến xe Active với doanh thu 0
            if (grouped.Count == 0)
            {
                var activeRoutes = await db.Routes
                    .AsNoTracking()
                    .Where(r => !r.IsDeleted && r.Status == "Active")
                    .OrderBy(r => r.Id)
                    .Take(5)
                    .ToListAsync();

                foreach (var r in activeRoutes)
                {
                    grouped.Add(new RevenueByRouteDto
                    {
                        RouteId = r.Id,
                        RouteCode = r.RouteCode,
                        RouteName = r.RouteName,
                        Revenue = 0,
                        TicketCount = 0,
                        Percentage = 0
                    });
                }
            }

            return grouped;
        }

        /// <summary>
        /// Drill-down từ biểu đồ doanh thu: lấy danh sách vé hợp lệ (Paid, != Cancelled)
        /// theo ngày cụ thể hoặc theo tuyến trong khoảng ngày đang lọc trên Dashboard.
        /// </summary>
        public async Task<List<RecentTransactionDto>> GetTransactionsByFilterAsync(
            DateTime? date = null,
            int? routeId = null,
            int limit = 500,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            using var db = CreateContext();
            var (rangeStart, rangeEnd) = NormalizeOptionalRange(fromDate, toDate);

            var query = db.Tickets
                .Include(t => t.Route)
                .Include(t => t.Vehicle)
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.TicketStatus != "Cancelled" && t.PaymentStatus == "Paid");

            if (date.HasValue)
            {
                var start = date.Value.Date;
                var end = start.AddDays(1).AddTicks(-1);
                query = query.Where(t => t.DepartureTime >= start && t.DepartureTime <= end);
            }
            else
            {
                if (rangeStart.HasValue)
                {
                    query = query.Where(t => t.DepartureTime >= rangeStart.Value);
                }

                if (rangeEnd.HasValue)
                {
                    var end = rangeEnd.Value.AddDays(1).AddTicks(-1);
                    query = query.Where(t => t.DepartureTime <= end);
                }
            }

            if (routeId.HasValue)
                query = query.Where(t => t.RouteId == routeId.Value);

            if (limit <= 0)
                limit = 500;

            return await query
                .OrderByDescending(t => t.DepartureTime)
                .ThenByDescending(t => t.Id)
                .Take(limit)
                .Select(t => new RecentTransactionDto
                {
                    Id = t.Id,
                    TicketCode = t.TicketCode,
                    CustomerName = t.CustomerName,
                    CustomerPhone = t.CustomerPhone,
                    RouteName = t.Route != null ? t.Route.RouteName : "N/A",
                    VehiclePlate = t.Vehicle != null ? t.Vehicle.LicensePlate : "N/A",
                    SeatNumber = t.SeatNumber,
                    Price = t.Price,
                    DepartureTime = t.DepartureTime,
                    PaymentStatus = t.PaymentStatus,
                    TicketStatus = t.TicketStatus
                })
                .ToListAsync();
        }

        public async Task<List<RecentTransactionDto>> GetRecentTransactionsAsync(
            int limit = 10,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            using var db = CreateContext();
            var (start, endDate) = NormalizeOptionalRange(fromDate, toDate);

            var query = db.Tickets
                .Include(t => t.Route)
                .Include(t => t.Vehicle)
                .AsNoTracking()
                .Where(t => !t.IsDeleted);

            if (start.HasValue)
            {
                query = query.Where(t => t.DepartureTime >= start.Value);
            }

            if (endDate.HasValue)
            {
                var end = endDate.Value.AddDays(1).AddTicks(-1);
                query = query.Where(t => t.DepartureTime <= end);
            }

            return await query
                .OrderByDescending(t => t.Id)
                .Take(limit)
                .Select(t => new RecentTransactionDto
                {
                    Id = t.Id,
                    TicketCode = t.TicketCode,
                    CustomerName = t.CustomerName,
                    CustomerPhone = t.CustomerPhone,
                    RouteName = t.Route != null ? t.Route.RouteName : "N/A",
                    VehiclePlate = t.Vehicle != null ? t.Vehicle.LicensePlate : "N/A",
                    SeatNumber = t.SeatNumber,
                    Price = t.Price,
                    DepartureTime = t.DepartureTime,
                    PaymentStatus = t.PaymentStatus,
                    TicketStatus = t.TicketStatus
                })
                .ToListAsync();
        }
    }
}
