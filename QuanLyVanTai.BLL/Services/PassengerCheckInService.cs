using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;
using ZXing;
using ZXing.Windows.Compatibility;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Service nghiệp vụ Quét mã QR & Check-in hành khách lên xe (dành cho Nhân viên / Lơ xe)
    /// </summary>
    public class PassengerCheckInService
    {
        /// <summary>Thời gian ân hạn sau giờ khởi hành vẫn cho phép check-in lên xe (phút).</summary>
        public static readonly TimeSpan DepartureGracePeriod = TimeSpan.FromMinutes(5);

        /// <summary>Khoảng thời gian cho phép check-in sớm qua mốc 0h cho chuyến rạng sáng hôm sau (VD: 00:00–00:59).</summary>
        public static readonly TimeSpan EarlyNextDayCheckInWindow = TimeSpan.FromMinutes(60);

        private readonly AppDbContext? _injectedContext;
        private readonly Func<DateTime> _nowProvider;

        public PassengerCheckInService() : this(() => DateTime.Now) { }

        public PassengerCheckInService(Func<DateTime> nowProvider)
        {
            _nowProvider = nowProvider ?? (() => DateTime.Now);
        }

        public PassengerCheckInService(AppDbContext context, Func<DateTime>? nowProvider = null)
        {
            _injectedContext = context;
            _nowProvider = nowProvider ?? (() => DateTime.Now);
        }

        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        /// <summary>
        /// Giải mã nội dung Barcode / QR Code từ ảnh Bitmap trong bộ nhớ
        /// </summary>
        public string? DecodeQrFromBitmap(Bitmap bitmap)
        {
            if (bitmap == null) return null;

            try
            {
                var reader = new BarcodeReader
                {
                    AutoRotate = true,
                    Options = new ZXing.Common.DecodingOptions
                    {
                        TryHarder = true,
                        TryInverted = true,
                        PossibleFormats = new List<BarcodeFormat>
                        {
                            BarcodeFormat.QR_CODE,
                            BarcodeFormat.CODE_128,
                            BarcodeFormat.CODE_39
                        }
                    }
                };

                var result = reader.Decode(bitmap);
                return result?.Text?.Trim();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Đọc và giải mã mã QR từ tệp tin hình ảnh trên đĩa (PNG, JPG, BMP)
        /// </summary>
        public string? DecodeQrFromFile(string imageFilePath)
        {
            if (string.IsNullOrWhiteSpace(imageFilePath) || !File.Exists(imageFilePath))
                return null;

            try
            {
                using var bitmap = new Bitmap(imageFilePath);
                return DecodeQrFromBitmap(bitmap);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Trích xuất mã vé điện tử từ chuỗi mã QR chuẩn (mã vé 6 ký tự) hoặc chuỗi quét trực tiếp.
        /// Tương thích cả chuỗi mã vé thuần (VD: K7M9P2) lẫn định dạng cũ QLVT|MAVE:{TicketCode}|...
        /// </summary>
        public string ParseTicketCode(string? rawQrOrCode)
        {
            if (string.IsNullOrWhiteSpace(rawQrOrCode))
                return string.Empty;

            string payload = rawQrOrCode.Trim();

            // Trường hợp 1: Chứa khóa MAVE:...
            var match = Regex.Match(payload, @"MAVE[:=]([A-Za-z0-9_\-]+)", RegexOptions.IgnoreCase);
            if (match.Success && match.Groups.Count > 1)
            {
                return match.Groups[1].Value.Trim().ToUpperInvariant();
            }

            // Trường hợp 2: Định dạng phân tách bởi ký tự '|'
            if (payload.Contains('|'))
            {
                var parts = payload.Split('|', StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    if (part.StartsWith("MAVE:", StringComparison.OrdinalIgnoreCase))
                    {
                        return part.Substring(5).Trim().ToUpperInvariant();
                    }
                }
            }

            // Trường hợp 3: Chuỗi mã vé trực tiếp (VD: K7M9P2 hoặc mã cũ)
            return payload.ToUpperInvariant();
        }

        /// <summary>
        /// Xử lý Check-in hành khách: đối chiếu cơ sở dữ liệu, kiểm tra hợp lệ và tự động đổi trạng thái sang "Boarded"
        /// </summary>
        public async Task<CheckInResultDto> ProcessCheckInAsync(string qrPayloadOrCode, string? staffUsername = null)
        {
            DateTime now = _nowProvider();
            string ticketCode = ParseTicketCode(qrPayloadOrCode);

            if (string.IsNullOrWhiteSpace(ticketCode))
            {
                return new CheckInResultDto
                {
                    Success = false,
                    Status = CheckInStatus.InvalidQr,
                    Message = "Mã QR hoặc dữ liệu quét không hợp lệ (không tìm thấy mã vé).",
                    CheckInTime = now
                };
            }

            var db = CreateContext();
            try
            {
                var ticket = await db.Tickets
                    .Include(t => t.Route)
                    .Include(t => t.Vehicle)
                    .FirstOrDefaultAsync(t => !t.IsDeleted && t.TicketCode.ToUpper() == ticketCode);

                if (ticket == null)
                {
                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.NotFound,
                        TicketCode = ticketCode,
                        Message = $"Không tìm thấy vé '{ticketCode}' trên hệ thống dữ liệu.",
                        CheckInTime = now
                    };
                }

                string routeName = ticket.Route?.RouteName ?? "Tuyến liên tỉnh";
                string vehiclePlate = ticket.Vehicle?.LicensePlate ?? "—";

                // Kiểm tra 1: Vé đã bị hủy
                if (string.Equals(ticket.TicketStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.Cancelled,
                        TicketId = ticket.Id,
                        TicketCode = ticket.TicketCode,
                        CustomerName = ticket.CustomerName,
                        CustomerPhone = ticket.CustomerPhone,
                        RouteName = routeName,
                        VehiclePlate = vehiclePlate,
                        SeatNumber = ticket.SeatNumber,
                        Price = ticket.Price,
                        DepartureTime = ticket.DepartureTime,
                        Message = $"Vé {ticket.TicketCode} ĐÃ BỊ HỦY trước đó! Không được phép cho hành khách lên xe.",
                        CheckInTime = now
                    };
                }

                // Kiểm tra 2: Chưa thanh toán
                if (!string.Equals(ticket.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase))
                {
                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.Unpaid,
                        TicketId = ticket.Id,
                        TicketCode = ticket.TicketCode,
                        CustomerName = ticket.CustomerName,
                        CustomerPhone = ticket.CustomerPhone,
                        RouteName = routeName,
                        VehiclePlate = vehiclePlate,
                        SeatNumber = ticket.SeatNumber,
                        Price = ticket.Price,
                        DepartureTime = ticket.DepartureTime,
                        Message = $"Vé {ticket.TicketCode} CHƯA THANH TOÁN (Trạng thái: {ticket.PaymentStatus}). Vui lòng thu tiền trước khi cho lên xe!",
                        CheckInTime = now
                    };
                }

                // Kiểm tra 3: Đã Check-in lên xe trước đó
                if (string.Equals(ticket.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase))
                {
                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.AlreadyBoarded,
                        TicketId = ticket.Id,
                        TicketCode = ticket.TicketCode,
                        CustomerName = ticket.CustomerName,
                        CustomerPhone = ticket.CustomerPhone,
                        RouteName = routeName,
                        VehiclePlate = vehiclePlate,
                        SeatNumber = ticket.SeatNumber,
                        Price = ticket.Price,
                        DepartureTime = ticket.DepartureTime,
                        CheckInTime = ticket.UpdatedAt?.ToLocalTime() ?? now,
                        CheckedInBy = ticket.UpdatedBy ?? "Nhân viên",
                        Message = $"CẢNH BÁO: Vé {ticket.TicketCode} đã được check-in lên xe lúc {(ticket.UpdatedAt?.ToLocalTime().ToString("HH:mm dd/MM/yyyy") ?? "trước đó")}!"
                    };
                }

                // Kiểm tra 4: Vé đã hoàn thành
                if (string.Equals(ticket.TicketStatus, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.Expired,
                        TicketId = ticket.Id,
                        TicketCode = ticket.TicketCode,
                        CustomerName = ticket.CustomerName,
                        CustomerPhone = ticket.CustomerPhone,
                        RouteName = routeName,
                        VehiclePlate = vehiclePlate,
                        SeatNumber = ticket.SeatNumber,
                        Price = ticket.Price,
                        DepartureTime = ticket.DepartureTime,
                        CheckInTime = now,
                        Message = $"VÉ ĐÃ HOÀN THÀNH: Chuyến xe của vé {ticket.TicketCode} đã kết thúc trước đó, không thể check-in lại!"
                    };
                }

                // Kiểm tra 5: Cho phép check-in chuyến trong ngày hôm nay hoặc chuyến rạng sáng hôm sau nằm trong cửa sổ 60 phút
                bool isSameDay = ticket.DepartureTime.Date == now.Date;
                bool isEarlyNextDayWithinWindow = ticket.DepartureTime.Date == now.Date.AddDays(1)
                    && ticket.DepartureTime >= now
                    && (ticket.DepartureTime - now) <= EarlyNextDayCheckInWindow;

                if (!isSameDay && !isEarlyNextDayWithinWindow)
                {
                    string dateIssueMsg = ticket.DepartureTime.Date > now.Date
                        ? $"SAI NGÀY KHỞI HÀNH (CHUYẾN HÔM SAU): Vé {ticket.TicketCode} thuộc chuyến ngày {ticket.DepartureTime:dd/MM/yyyy HH:mm}. Hệ thống chỉ cho phép check-in các chuyến trong ngày hôm nay ({now:dd/MM/yyyy})!"
                        : $"VÉ QUÁ NGÀY: Vé {ticket.TicketCode} thuộc chuyến ngày {ticket.DepartureTime:dd/MM/yyyy HH:mm}, không thuộc ngày hôm nay ({now:dd/MM/yyyy})!";

                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.WrongDate,
                        TicketId = ticket.Id,
                        TicketCode = ticket.TicketCode,
                        CustomerName = ticket.CustomerName,
                        CustomerPhone = ticket.CustomerPhone,
                        RouteName = routeName,
                        VehiclePlate = vehiclePlate,
                        SeatNumber = ticket.SeatNumber,
                        Price = ticket.Price,
                        DepartureTime = ticket.DepartureTime,
                        CheckInTime = now,
                        Message = dateIssueMsg
                    };
                }

                // Kiểm tra 6: Chuyến hôm nay nhưng đã quá giờ khởi hành vượt thời gian ân hạn (5 phút)
                if (now - ticket.DepartureTime > DepartureGracePeriod)
                {
                    return new CheckInResultDto
                    {
                        Success = false,
                        Status = CheckInStatus.Expired,
                        TicketId = ticket.Id,
                        TicketCode = ticket.TicketCode,
                        CustomerName = ticket.CustomerName,
                        CustomerPhone = ticket.CustomerPhone,
                        RouteName = routeName,
                        VehiclePlate = vehiclePlate,
                        SeatNumber = ticket.SeatNumber,
                        Price = ticket.Price,
                        DepartureTime = ticket.DepartureTime,
                        CheckInTime = now,
                        Message = $"ĐÃ QUA GIỜ KHỞI HÀNH: Chuyến xe của vé {ticket.TicketCode} khởi hành lúc {ticket.DepartureTime:HH:mm} (hiện tại {now:HH:mm}, quá thời gian ân hạn {(int)DepartureGracePeriod.TotalMinutes} phút), không thể check-in!"
                    };
                }

                // Hợp lệ: Thực hiện Check-in đổi trạng thái vé
                string staff = !string.IsNullOrWhiteSpace(staffUsername) ? staffUsername : "StaffCheckIn";
                ticket.TicketStatus = "Boarded";
                ticket.UpdatedAt = DateTime.UtcNow;
                ticket.UpdatedBy = staff;

                await db.SaveChangesAsync();

                return new CheckInResultDto
                {
                    Success = true,
                    Status = CheckInStatus.Success,
                    TicketId = ticket.Id,
                    TicketCode = ticket.TicketCode,
                    CustomerName = ticket.CustomerName,
                    CustomerPhone = ticket.CustomerPhone,
                    RouteName = routeName,
                    VehiclePlate = vehiclePlate,
                    SeatNumber = ticket.SeatNumber,
                    Price = ticket.Price,
                    DepartureTime = ticket.DepartureTime,
                    CheckInTime = now,
                    CheckedInBy = staff,
                    Message = $"Check-in THÀNH CÔNG! Ghế: {ticket.SeatNumber} - Mời khách {ticket.CustomerName} lên xe."
                };
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        /// <summary>
        /// Hoàn tác Check-in (chuyển trạng thái từ Boarded trở lại Booked khi quét nhầm)
        /// </summary>
        public async Task<bool> RevertCheckInAsync(string ticketCode, string? staffUsername = null)
        {
            string normalizedCode = ParseTicketCode(ticketCode);
            if (string.IsNullOrWhiteSpace(normalizedCode)) return false;

            var db = CreateContext();
            try
            {
                var ticket = await db.Tickets.FirstOrDefaultAsync(t => !t.IsDeleted && t.TicketCode.ToUpper() == normalizedCode);
                if (ticket == null || !string.Equals(ticket.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase)) return false;

                ticket.TicketStatus = "Booked";
                ticket.UpdatedAt = DateTime.UtcNow;
                ticket.UpdatedBy = !string.IsNullOrWhiteSpace(staffUsername) ? staffUsername.Trim() : "StaffCheckIn";

                await db.SaveChangesAsync();
                return true;
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        /// <summary>
        /// Lấy danh sách hành khách đã check-in lên xe trong ngày hôm nay (theo giờ cục bộ, không bị cắt 100 bản ghi)
        /// </summary>
        public async Task<List<CheckedInPassengerDto>> GetTodayCheckedInTicketsAsync(int? routeId = null)
        {
            var db = CreateContext();
            try
            {
                var today = _nowProvider().Date;
                var tomorrow = today.AddDays(1);

                var query = db.Tickets
                    .Include(t => t.Route)
                    .Include(t => t.Vehicle)
                    .AsNoTracking()
                    .Where(t => !t.IsDeleted &&
                                t.TicketStatus == "Boarded" &&
                                t.DepartureTime >= today &&
                                t.DepartureTime < tomorrow);

                if (routeId.HasValue && routeId.Value > 0)
                {
                    query = query.Where(t => t.RouteId == routeId.Value);
                }

                var list = await query
                    .OrderByDescending(t => t.UpdatedAt)
                    .ToListAsync();

                return list.Select(t => new CheckedInPassengerDto
                {
                    TicketId = t.Id,
                    TicketCode = t.TicketCode,
                    CustomerName = t.CustomerName,
                    CustomerPhone = t.CustomerPhone,
                    SeatNumber = t.SeatNumber,
                    RouteName = t.Route?.RouteName ?? "—",
                    VehiclePlate = t.Vehicle?.LicensePlate ?? "—",
                    Price = t.Price,
                    DepartureTime = t.DepartureTime,
                    CheckInTime = t.UpdatedAt?.ToLocalTime() ?? t.CreatedAt.ToLocalTime(),
                    CheckedInBy = t.UpdatedBy ?? "—"
                }).ToList();
            }
            finally
            {
                if (ShouldDisposeContext)
                {
                    await db.DisposeAsync();
                }
            }
        }

        /// <summary>
        /// Thống kê số lượng khách check-in theo từng chuyến trong ngày hôm nay (Realtime)
        /// </summary>
        public async Task<List<TripCheckInStatDto>> GetTodayTripCheckInStatsAsync(int? routeId = null)
        {
            var db = CreateContext();
            try
            {
                var today = _nowProvider().Date;
                var tomorrow = today.AddDays(1);

                var scheduleQuery = db.Schedules
                    .Include(s => s.Route)
                    .Include(s => s.Vehicle)
                    .AsNoTracking()
                    .Where(s => !s.IsDeleted &&
                                s.Status != "Cancelled" &&
                                s.DepartureTime >= today &&
                                s.DepartureTime < tomorrow);

                if (routeId.HasValue && routeId.Value > 0)
                    scheduleQuery = scheduleQuery.Where(s => s.RouteId == routeId.Value);

                var schedules = await scheduleQuery
                    .OrderBy(s => s.DepartureTime)
                    .ToListAsync();

                var ticketQuery = db.Tickets
                    .Include(t => t.Route)
                    .Include(t => t.Vehicle)
                    .AsNoTracking()
                    .Where(t => !t.IsDeleted &&
                                t.TicketStatus != "Cancelled" &&
                                t.PaymentStatus == "Paid" &&
                                t.DepartureTime >= today &&
                                t.DepartureTime < tomorrow);

                if (routeId.HasValue && routeId.Value > 0)
                    ticketQuery = ticketQuery.Where(t => t.RouteId == routeId.Value);

                var todayTickets = await ticketQuery.ToListAsync();

                var statsByKey = new Dictionary<(int RouteId, int VehicleId, int Hour), TripCheckInStatDto>();

                foreach (var s in schedules)
                {
                    var key = (s.RouteId, s.VehicleId, s.DepartureTime.Hour);
                    if (!statsByKey.ContainsKey(key))
                    {
                        statsByKey[key] = new TripCheckInStatDto
                        {
                            ScheduleId = s.Id,
                            ScheduleCode = s.ScheduleCode,
                            RouteId = s.RouteId,
                            RouteName = s.Route?.RouteName ?? $"Tuyến #{s.RouteId}",
                            VehicleId = s.VehicleId,
                            VehiclePlate = s.Vehicle?.LicensePlate ?? "—",
                            DepartureTime = s.DepartureTime,
                            ScheduleStatus = s.Status,
                            TotalSeats = s.Vehicle?.TotalSeats ?? 0
                        };
                    }
                }

                foreach (var t in todayTickets)
                {
                    var key = (t.RouteId, t.VehicleId, t.DepartureTime.Hour);
                    if (!statsByKey.TryGetValue(key, out var stat))
                    {
                        stat = new TripCheckInStatDto
                        {
                            ScheduleId = 0,
                            ScheduleCode = "—",
                            RouteId = t.RouteId,
                            RouteName = t.Route?.RouteName ?? $"Tuyến #{t.RouteId}",
                            VehicleId = t.VehicleId,
                            VehiclePlate = t.Vehicle?.LicensePlate ?? "—",
                            DepartureTime = t.DepartureTime,
                            ScheduleStatus = "Scheduled",
                            TotalSeats = t.Vehicle?.TotalSeats ?? 0
                        };
                        statsByKey[key] = stat;
                    }

                    stat.PaidTicketsCount++;
                    if (string.Equals(t.TicketStatus, "Boarded", StringComparison.OrdinalIgnoreCase))
                    {
                        stat.CheckedInCount++;
                    }
                }

                return statsByKey.Values
                    .OrderBy(x => x.DepartureTime)
                    .ThenBy(x => x.RouteName)
                    .ToList();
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
