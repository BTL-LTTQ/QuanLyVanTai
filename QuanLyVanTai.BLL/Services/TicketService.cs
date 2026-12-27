using System.Globalization;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    public class TicketFilterCriteria
    {
        public string? Keyword { get; set; }
        public int? AccountId { get; set; }
        public string? RouteId { get; set; }
        public string? PaymentStatus { get; set; }
        public string? TicketStatus { get; set; }
        public DateTime? DepartureFrom { get; set; }
        public DateTime? DepartureTo { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }

    public class TicketService
    {
        private readonly AppDbContext? _injectedContext;

        public TicketService() { }

        public TicketService(AppDbContext context)
        {
            _injectedContext = context;
        }

        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        public async Task<List<Ticket>> GetAllTicketsAsync()
        {
            var db = CreateContext();
            try
            {
                return await db.Tickets
                    .Include(t => t.Route)
                    .Include(t => t.Vehicle)
                    .Include(t => t.Account)
                    .AsNoTracking()
                    .OrderByDescending(t => t.Id)
                    .ToListAsync();
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public async Task<List<Ticket>> SearchAndFilterTicketsAsync(TicketFilterCriteria criteria)
        {
            var db = CreateContext();
            try
            {
                var query = db.Tickets
                    .Include(t => t.Route)
                    .Include(t => t.Vehicle)
                    .Include(t => t.Account)
                    .AsNoTracking()
                    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(criteria.Keyword))
            {
                string kw = criteria.Keyword.Trim().ToLower();
                query = query.Where(t =>
                    t.TicketCode.ToLower().Contains(kw) ||
                    t.CustomerName.ToLower().Contains(kw) ||
                    t.CustomerPhone.Contains(kw) ||
                    (t.CustomerEmail != null && t.CustomerEmail.ToLower().Contains(kw)) ||
                    t.SeatNumber.ToLower().Contains(kw) ||
                    (t.Route != null && (t.Route.RouteName.ToLower().Contains(kw) || t.Route.RouteCode.ToLower().Contains(kw))) ||
                    (t.Vehicle != null && t.Vehicle.LicensePlate.ToLower().Contains(kw)));
            }

            if (criteria.AccountId.HasValue)
                query = query.Where(t => t.AccountId == criteria.AccountId.Value);

            if (!string.IsNullOrWhiteSpace(criteria.RouteId) && criteria.RouteId != "Tất cả"
                && int.TryParse(criteria.RouteId, out int routeId))
            {
                query = query.Where(t => t.RouteId == routeId);
            }

            if (!string.IsNullOrWhiteSpace(criteria.PaymentStatus) && criteria.PaymentStatus != "Tất cả")
                query = query.Where(t => t.PaymentStatus == criteria.PaymentStatus);

            if (!string.IsNullOrWhiteSpace(criteria.TicketStatus) && criteria.TicketStatus != "Tất cả")
                query = query.Where(t => t.TicketStatus == criteria.TicketStatus);

            if (criteria.DepartureFrom.HasValue)
                query = query.Where(t => t.DepartureTime >= criteria.DepartureFrom.Value);

            if (criteria.DepartureTo.HasValue)
            {
                var toDate = criteria.DepartureTo.Value.Date;
                if (toDate < DateTime.MaxValue.Date)
                {
                    var exclusiveEnd = toDate.AddDays(1);
                    query = query.Where(t => t.DepartureTime < exclusiveEnd);
                }
            }

            if (criteria.MinPrice.HasValue)
                query = query.Where(t => t.Price >= criteria.MinPrice.Value);

            if (criteria.MaxPrice.HasValue)
                query = query.Where(t => t.Price <= criteria.MaxPrice.Value);

            return await query.OrderByDescending(t => t.Id).ToListAsync();
        }
        finally
        {
            if (ShouldDisposeContext)
            {
                await db.DisposeAsync();
            }
        }
    }

        public const int TicketCodeLength = 6;
        private const string TicketCodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        /// <summary>
        /// Sinh ngẫu nhiên một mã vé 6 ký tự chữ hoa và số dễ đọc (loại bỏ 0/O, 1/I để tránh nhầm lẫn).
        /// </summary>
        public static string GenerateRandomTicketCode()
        {
            Span<char> buffer = stackalloc char[TicketCodeLength];
            for (int i = 0; i < TicketCodeLength; i++)
            {
                buffer[i] = TicketCodeAlphabet[RandomNumberGenerator.GetInt32(TicketCodeAlphabet.Length)];
            }

            return new string(buffer);
        }

        internal static async Task AcquireTripSeatLockAsync(AppDbContext db, int vehicleId, DateTime departureTime)
        {
            if (!db.Database.IsSqlServer())
            {
                return;
            }

            string resource = $"QLVT_SEAT_LOCK_{vehicleId}_{departureTime:yyyyMMddHH}";
            // Khóa giao dịch theo (xe, khung giờ) để chống phantom read khi 2 cửa sổ cùng đặt 1 ghế.
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                DECLARE @lockResult int;
                EXEC @lockResult = sys.sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                IF @lockResult < 0
                    THROW 51000, N'Hệ thống đang xử lý đặt ghế cho chuyến này. Vui lòng thử lại.', 1;
                """);
        }

        internal static async Task<List<string>> AllocateTicketCodesAsync(AppDbContext db, int quantity)
        {
            if (quantity <= 0)
            {
                return new List<string>();
            }

            if (db.Database.IsSqlServer())
            {
                // Giữ khóa tới khi lưu xong để hai phiên đặt vé không cùng cấp trùng mã ngẫu nhiên.
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    DECLARE @lockResult int;
                    EXEC @lockResult = sys.sp_getapplock @Resource = N'QLVT_TICKET_CODE_ALLOC', @LockMode = 'Exclusive',
                        @LockOwner = 'Transaction', @LockTimeout = 10000;
                    IF @lockResult < 0
                        THROW 51000, N'Không thể cấp mã vé lúc này. Vui lòng thử lại.', 1;
                    """);
            }

            var allocated = new List<string>(quantity);
            var allocatedSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int attempt = 0; attempt < 10 && allocated.Count < quantity; attempt++)
            {
                int remaining = quantity - allocated.Count;
                var candidates = new List<string>(remaining);
                var batchSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                while (candidates.Count < remaining)
                {
                    string candidate = GenerateRandomTicketCode();
                    if (!allocatedSet.Contains(candidate) && batchSet.Add(candidate))
                    {
                        candidates.Add(candidate);
                    }
                }

                var existing = await db.Tickets.IgnoreQueryFilters()
                    .Where(t => candidates.Contains(t.TicketCode))
                    .Select(t => t.TicketCode)
                    .ToListAsync();

                var existingSet = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
                foreach (string candidate in candidates)
                {
                    if (!existingSet.Contains(candidate) && allocatedSet.Add(candidate))
                    {
                        allocated.Add(candidate);
                    }
                }
            }

            if (allocated.Count < quantity)
            {
                throw new InvalidOperationException("Không thể cấp đủ mã vé ngẫu nhiên duy nhất. Vui lòng thử lại.");
            }

            return allocated;
        }

        public async Task<(bool Success, string Message, Ticket? Ticket)> CreateTicketAsync(Ticket ticket)
        {
            if (ticket == null)
                return (false, "Dữ liệu vé không hợp lệ!", null);

            string cleanName = ticket.CustomerName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanName))
                return (false, "Tên hành khách không được để trống!", null);

            string cleanPhone = ticket.CustomerPhone?.Trim() ?? string.Empty;
            if (!System.Text.RegularExpressions.Regex.IsMatch(cleanPhone, @"^[0-9]{9,11}$"))
                return (false, "Số điện thoại hành khách không hợp lệ!", null);

            string? cleanEmail = string.IsNullOrWhiteSpace(ticket.CustomerEmail) ? null : ticket.CustomerEmail.Trim();
            if (cleanEmail != null && (cleanEmail.Length > 100 || !System.Text.RegularExpressions.Regex.IsMatch(cleanEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
                return (false, "Địa chỉ email không đúng định dạng!", null);

            string normalizedSeat = ticket.SeatNumber?.Trim().ToUpperInvariant() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedSeat))
                return (false, "Số ghế không được để trống!", null);
            if (normalizedSeat.Length > 10)
                return (false, "Số ghế tối đa 10 ký tự!", null);

            if (ticket.Price <= 0)
                return (false, "Giá vé phải lớn hơn 0!", null);

            if (ticket.DepartureTime <= DateTime.Now)
                return (false, "Thời gian khởi hành không được ở trong quá khứ!", null);

            var db = CreateContext();
            try
            {
                await using var transaction = await db.Database.BeginTransactionAsync();
                var route = await db.Routes.FindAsync(ticket.RouteId);
                if (route == null)
                    return (false, "Không tìm thấy tuyến xe!", null);

                var vehicle = await db.Vehicles.FindAsync(ticket.VehicleId);
                if (vehicle == null)
                    return (false, "Không tìm thấy phương tiện!", null);

                if (string.Equals(vehicle.Status, "Maintenance", StringComparison.OrdinalIgnoreCase))
                    return (false, "Phương tiện đang bảo trì, không thể bán vé!", null);

                if (vehicle.RouteId.HasValue && vehicle.RouteId.Value != ticket.RouteId)
                    return (false, "Phương tiện không thuộc tuyến xe đã chọn!", null);

                var dep = ticket.DepartureTime;
                var hourStart = new DateTime(dep.Year, dep.Month, dep.Day, dep.Hour, 0, 0, dep.Kind);
                var hourEnd = hourStart.AddHours(1);
                await AcquireTripSeatLockAsync(db, ticket.VehicleId, hourStart);
                // Kiểm tra ghế trùng: cùng xe + cùng số ghế + cùng khung giờ khởi hành (đồng bộ với CustomerBookingService), vé chưa bị hủy
                bool seatTaken = await db.Tickets.AnyAsync(t =>
                    t.VehicleId == ticket.VehicleId &&
                    t.SeatNumber.ToUpper() == normalizedSeat &&
                    t.DepartureTime >= hourStart &&
                    t.DepartureTime < hourEnd &&
                    t.TicketStatus != "Cancelled");

                if (seatTaken)
                    return (false, $"Ghế {normalizedSeat} đã được đặt trên chuyến này! Vui lòng chọn ghế khác.", null);

                var ticketCodes = await AllocateTicketCodesAsync(db, 1);

                ticket.CustomerName = cleanName;
                ticket.CustomerPhone = cleanPhone;
                ticket.CustomerEmail = cleanEmail;
                ticket.SeatNumber = normalizedSeat;
                ticket.PaymentStatus = string.IsNullOrWhiteSpace(ticket.PaymentStatus) ? "Pending" : ticket.PaymentStatus.Trim();
                ticket.TicketStatus = string.IsNullOrWhiteSpace(ticket.TicketStatus) ? "Booked" : ticket.TicketStatus.Trim();
                ticket.TicketCode = ticketCodes[0];
                db.Tickets.Add(ticket);
                await db.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, $"Đặt vé thành công! Mã vé: {ticket.TicketCode}", ticket);
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public async Task<(bool Success, string Message)> UpdateTicketAsync(Ticket ticket)
        {
            if (ticket == null)
                return (false, "Dữ liệu vé không hợp lệ!");

            if (string.IsNullOrWhiteSpace(ticket.CustomerName))
                return (false, "Tên hành khách không được để trống!");

            string cleanPhone = ticket.CustomerPhone?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanPhone))
                return (false, "Số điện thoại hành khách không được để trống!");
            if (!System.Text.RegularExpressions.Regex.IsMatch(cleanPhone, @"^[0-9]{9,11}$"))
                return (false, "Số điện thoại hành khách không hợp lệ!");

            string? cleanEmail = string.IsNullOrWhiteSpace(ticket.CustomerEmail) ? null : ticket.CustomerEmail.Trim();
            if (cleanEmail != null && (cleanEmail.Length > 100 || !System.Text.RegularExpressions.Regex.IsMatch(cleanEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
                return (false, "Địa chỉ email không đúng định dạng!");

            var db = CreateContext();
            try
            {
                var existing = await db.Tickets.FindAsync(ticket.Id);
                if (existing == null)
                    return (false, "Không tìm thấy vé cần cập nhật!");

                if (string.Equals(existing.TicketStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
                    return (false, "Vé đã hủy, không thể chỉnh sửa thông tin!");

                if (string.Equals(existing.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(existing.TicketStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                    return (false, "Vé đã check-in lên xe hoặc đã hoàn thành, không thể chỉnh sửa thông tin!");

                // Chỉ cập nhật thông tin liên hệ hành khách; giữ nguyên tuyến, xe, ghế, giá vé và giờ khởi hành.
                existing.CustomerName = ticket.CustomerName.Trim();
                existing.CustomerPhone = cleanPhone;
                existing.CustomerEmail = cleanEmail;
                existing.UpdatedAt = DateTime.UtcNow;

                await db.SaveChangesAsync();
                return (true, "Cập nhật thông tin hành khách thành công!");
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public Task<(bool Success, string Message)> CancelTicketAsync(int ticketId)
            => CancelTicketAsync(ticketId, isStaffCounterCancel: false);

        public async Task<(bool Success, string Message)> CancelTicketAsync(int ticketId, bool isStaffCounterCancel)
        {
            var db = CreateContext();
            try
            {
                var ticket = await db.Tickets.FindAsync(ticketId);
                if (ticket == null)
                    return (false, "Không tìm thấy vé cần hủy!");

                if (ticket.TicketStatus == "Cancelled")
                    return (false, "Vé đã được hủy trước đó!");

                if (ticket.TicketStatus is "Boarded" or "Completed")
                    return (false, "Vé đã check-in lên xe hoặc đã hoàn thành, không thể hủy!");

                // Quy định nghiệp vụ: Khách hàng chỉ được hủy trước giờ khởi hành tối thiểu 1 giờ;
                // nhân viên tại quầy có thể hủy vé trước khi xe khởi hành.
                if (ticket.DepartureTime <= DateTime.Now)
                    return (false, "Chuyến xe đã khởi hành, không thể hủy vé!");

                if (!isStaffCounterCancel && ticket.DepartureTime - DateTime.Now < TimeSpan.FromHours(1))
                {
                    var remaining = ticket.DepartureTime - DateTime.Now;
                    int remainingMinutes = Math.Max(0, (int)remaining.TotalMinutes);
                    return (false, $"Không thể hủy vé! Chuyến xe sẽ khởi hành sau {remainingMinutes} phút nữa.\nTheo quy định của hệ thống, quý khách chỉ được hủy vé trước giờ xe chạy tối thiểu 60 phút (1 giờ).");
                }

                bool wasPaid = string.Equals(ticket.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase);
                ticket.TicketStatus = "Cancelled";
                ticket.PaymentStatus = wasPaid ? "Refunded" : ticket.PaymentStatus;

                await db.SaveChangesAsync();
                return wasPaid
                    ? (true, $"Đã hủy vé đã thanh toán [{ticket.TicketCode}] và chuyển trạng thái hoàn tiền ({ticket.Price:N0} VNĐ) thành công!")
                    : (true, $"Đã hủy vé [{ticket.TicketCode}] thành công!");
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public async Task<(bool Success, string Message)> ConfirmCounterPaymentAsync(int ticketId)
        {
            var db = CreateContext();
            try
            {
                var ticket = await db.Tickets.FindAsync(ticketId);
                if (ticket == null)
                    return (false, "Không tìm thấy vé cần thu tiền!");

                if (string.Equals(ticket.TicketStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
                    return (false, "Vé đã bị hủy, không thể xác nhận thanh toán!");

                if (string.Equals(ticket.TicketStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                    return (false, "Vé đã hoàn thành, không thể xác nhận thanh toán!");

                if (string.Equals(ticket.PaymentStatus, "Refunded", StringComparison.OrdinalIgnoreCase))
                    return (false, $"Vé [{ticket.TicketCode}] đã hoàn tiền, không thể xác nhận thanh toán!");

                if (string.Equals(ticket.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase))
                    return (false, $"Vé [{ticket.TicketCode}] đã được thanh toán trước đó.");

                ticket.PaymentStatus = "Paid";
                await db.SaveChangesAsync();
                return (true, $"Đã xác nhận thu tiền tại quầy cho vé [{ticket.TicketCode}] ({ticket.Price:N0} VNĐ)!");
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public async Task<(bool Success, string Message)> DeleteTicketAsync(int ticketId)
        {
            var db = CreateContext();
            try
            {
                var ticket = await db.Tickets.FindAsync(ticketId);
                if (ticket == null)
                    return (false, "Không tìm thấy vé cần xóa!");

                if (string.Equals(ticket.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase))
                    return (false, "Vé đã thanh toán, không thể xóa trực tiếp! Vui lòng hủy vé để hoàn tiền.");

                if (string.Equals(ticket.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ticket.TicketStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                    return (false, "Vé đã check-in lên xe hoặc đã hoàn thành, không thể xóa!");

                db.Tickets.Remove(ticket);
                await db.SaveChangesAsync();
                return (true, $"Đã xóa vé [{ticket.TicketCode}] khỏi hệ thống!");
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public async Task<List<Route>> GetActiveRoutesAsync()
        {
            var db = CreateContext();
            try
            {
                return await db.Routes
                    .AsNoTracking()
                    .Where(r => r.Status == "Active")
                    .OrderBy(r => r.RouteName)
                    .ToListAsync();
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        public async Task<List<Vehicle>> GetVehiclesByRouteAsync(int routeId)
        {
            var db = CreateContext();
            try
            {
                return await db.Vehicles
                    .AsNoTracking()
                    .Where(v => v.RouteId == routeId && v.Status != "Maintenance")
                    .OrderBy(v => v.LicensePlate)
                    .ToListAsync();
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }
    }
}
