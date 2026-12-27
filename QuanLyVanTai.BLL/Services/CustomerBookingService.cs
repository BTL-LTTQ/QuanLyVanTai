using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ đặt vé khách hàng, áp dụng khuyến mãi, giao dịch CSDL và chuẩn bị dữ liệu xuất vé
    /// </summary>
    public class CustomerBookingService
    {
        private readonly AppDbContext? _injectedContext;

        // Phải đặt vé trước giờ khởi hành tối thiểu 30 phút
        public const int MinMinutesBeforeDeparture = 30;

        public CustomerBookingService() { }

        public CustomerBookingService(AppDbContext context)
        {
            _injectedContext = context;
        }

        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        /// <summary>
        /// Xác thực và tính toán giá trị chiết khấu của mã khuyến mãi (đọc từ bảng Promotions)
        /// </summary>
        public async Task<PromotionVerifyResultDto> VerifyPromotionAsync(string? code, decimal subTotal, int? accountId = null)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return new PromotionVerifyResultDto
                {
                    IsValid = false,
                    Message = "Chưa nhập mã khuyến mãi.",
                    DiscountAmount = 0,
                    FinalTotal = subTotal
                };
            }

            string cleanCode = code.Trim().ToUpperInvariant();

            var db = CreateContext();
            try
            {
                var promotion = await db.Promotions.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Code != null && p.Code.ToUpper() == cleanCode);

                DateTime today = DateTime.Today;
                if (promotion == null)
                {
                    return new PromotionVerifyResultDto
                    {
                        IsValid = false,
                        PromotionCode = cleanCode,
                        Message = $"Mã khuyến mãi '{cleanCode}' không tồn tại!",
                        DiscountAmount = 0,
                        FinalTotal = subTotal
                    };
                }

                if (promotion.Status != PromotionService.StatusActive)
                {
                    return new PromotionVerifyResultDto
                    {
                        IsValid = false,
                        PromotionCode = cleanCode,
                        Message = $"Mã khuyến mãi '{cleanCode}' đã kết thúc!",
                        DiscountAmount = 0,
                        FinalTotal = subTotal
                    };
                }

                if (today < promotion.StartDate.Date)
                {
                    return new PromotionVerifyResultDto
                    {
                        IsValid = false,
                        PromotionCode = cleanCode,
                        Message = $"Mã khuyến mãi '{cleanCode}' chưa đến thời gian áp dụng (bắt đầu từ {promotion.StartDate:dd/MM/yyyy})!",
                        DiscountAmount = 0,
                        FinalTotal = subTotal
                    };
                }

                if (today > promotion.EndDate.Date)
                {
                    return new PromotionVerifyResultDto
                    {
                        IsValid = false,
                        PromotionCode = cleanCode,
                        Message = $"Mã khuyến mãi '{cleanCode}' đã hết hạn (kết thúc ngày {promotion.EndDate:dd/MM/yyyy})!",
                        DiscountAmount = 0,
                        FinalTotal = subTotal
                    };
                }

                if (promotion.MinSubTotal.HasValue && subTotal < promotion.MinSubTotal.Value)
                {
                    return new PromotionVerifyResultDto
                    {
                        IsValid = false,
                        PromotionCode = cleanCode,
                        Message = $"Mã {cleanCode} chỉ áp dụng cho đơn từ {promotion.MinSubTotal.Value:N0} VNĐ trở lên!",
                        DiscountAmount = 0,
                        FinalTotal = subTotal
                    };
                }

                bool isPercent = !PromotionService.IsFixedAmountType(promotion.DiscountType);
                bool parsedOk = PromotionService.TryValidateDiscountValue(
                    promotion.DiscountValue, isPercent, out decimal value, out _, out _);
                if (!parsedOk || value <= 0 || (isPercent && value > 100))
                {
                    return new PromotionVerifyResultDto
                    {
                        IsValid = false,
                        PromotionCode = cleanCode,
                        Message = $"Mã khuyến mãi '{cleanCode}' có cấu hình giá trị không hợp lệ!",
                        DiscountAmount = 0,
                        FinalTotal = subTotal
                    };
                }

                // Mỗi tài khoản chỉ được dùng mỗi mã 1 lần; vé đã hủy (Cancelled) không tính nên mã được dùng lại
                if (accountId.HasValue)
                {
                    int uid = accountId.Value;
                    bool alreadyUsed = await db.Tickets.AnyAsync(t =>
                        t.AccountId == uid &&
                        t.PromotionCode != null &&
                        t.PromotionCode.ToUpper() == cleanCode &&
                        t.TicketStatus != "Cancelled");

                    if (alreadyUsed)
                    {
                        return new PromotionVerifyResultDto
                        {
                            IsValid = false,
                            PromotionCode = cleanCode,
                            Message = $"Mã khuyến mãi '{cleanCode}' đã được sử dụng. Mỗi tài khoản chỉ được dùng mã này 1 lần (hủy vé sẽ được dùng lại)!",
                            DiscountAmount = 0,
                            FinalTotal = subTotal
                        };
                    }
                }

                int percent = isPercent ? (int)Math.Round(value) : 0;
                decimal discount = isPercent
                    ? Math.Round(subTotal * value / 100m, 0)
                    : value;

                if (isPercent && promotion.MaxDiscount.HasValue && discount > promotion.MaxDiscount.Value)
                    discount = promotion.MaxDiscount.Value;

                discount = Math.Min(discount, subTotal);

                return new PromotionVerifyResultDto
                {
                    IsValid = true,
                    PromotionCode = cleanCode,
                    Description = promotion.Name,
                    DiscountPercent = percent,
                    DiscountAmount = discount,
                    FinalTotal = Math.Max(0, subTotal - discount),
                    MaxDiscount = promotion.MaxDiscount,
                    MinSubTotal = promotion.MinSubTotal,
                    Message = isPercent
                        ? $"Áp dụng thành công mã {cleanCode} (-{value:0.##}%)!"
                        : $"Đã giảm {discount:N0} VNĐ vào tổng tiền!"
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
        /// Tạo và đặt đồng thời N vé trong Transaction an toàn của EF Core
        /// </summary>
        public async Task<BookingResultDto> BookTicketsAsync(BookingRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.CustomerName))
                return new BookingResultDto { Success = false, Message = "Họ và tên khách hàng không được để trống!" };

            if (string.IsNullOrWhiteSpace(request.CustomerPhone))
                return new BookingResultDto { Success = false, Message = "Số điện thoại không được để trống!" };

            if (request.SelectedSeats == null || request.SelectedSeats.Count == 0)
                return new BookingResultDto { Success = false, Message = "Vui lòng chọn ít nhất 1 chỗ ngồi trên sơ đồ!" };

            if (request.DepartureTime <= DateTime.Now.AddMinutes(MinMinutesBeforeDeparture))
                return new BookingResultDto { Success = false, Message = "Chuyến xe đã khởi hành hoặc sắp khởi hành (dưới 30 phút), không thể đặt vé!" };

            var normalizedSeats = request.SelectedSeats
                .Select(s => (s ?? string.Empty).Trim().ToUpperInvariant())
                .ToList();

            if (normalizedSeats.Any(string.IsNullOrWhiteSpace))
                return new BookingResultDto { Success = false, Message = "Danh sách ghế chọn chứa mã ghế không hợp lệ!" };

            if (normalizedSeats.Distinct(StringComparer.OrdinalIgnoreCase).Count() != normalizedSeats.Count)
                return new BookingResultDto { Success = false, Message = "Danh sách ghế chọn bị trùng lặp! Vui lòng kiểm tra lại." };

            var db = CreateContext();
            try
            {
                using var transaction = await db.Database.BeginTransactionAsync();

                try
                {
                    var vehicle = await db.Vehicles
                        .Include(v => v.Route)
                        .FirstOrDefaultAsync(v => v.Id == request.VehicleId);

                    if (vehicle == null)
                        return new BookingResultDto { Success = false, Message = "Phương tiện không tồn tại!" };

                    if (string.Equals(vehicle.Status, "Maintenance", StringComparison.OrdinalIgnoreCase))
                        return new BookingResultDto { Success = false, Message = "Phương tiện đang bảo trì, không thể đặt vé!" };

                    int routeId = request.RouteId > 0 ? request.RouteId : (vehicle.RouteId ?? 0);
                    var route = await db.Routes.FindAsync(routeId);
                    if (route == null)
                        return new BookingResultDto { Success = false, Message = "Không tìm thấy thông tin tuyến xe!" };

                    var dep = request.DepartureTime;
                    var hourStart = new DateTime(dep.Year, dep.Month, dep.Day, dep.Hour, 0, 0, dep.Kind);
                    var hourEnd = hourStart.AddHours(1);

                    // Khóa theo (xe, khung giờ) để chống phantom read khi 2 cửa sổ cùng đặt 1 ghế
                    await TicketService.AcquireTripSeatLockAsync(db, request.VehicleId, hourStart);

                    // 1. Kiểm tra tranh chấp ghế đồng thời (Concurrency check) theo khung giờ
                    var bookedSeats = await db.Tickets
                        .Where(t => t.VehicleId == request.VehicleId &&
                                    t.DepartureTime >= hourStart &&
                                    t.DepartureTime < hourEnd &&
                                    t.TicketStatus != "Cancelled" &&
                                    normalizedSeats.Contains(t.SeatNumber.ToUpper()))
                        .Select(t => t.SeatNumber.ToUpper())
                        .Distinct()
                        .ToListAsync();

                    if (bookedSeats.Any())
                    {
                        await transaction.RollbackAsync();
                        return new BookingResultDto
                        {
                            Success = false,
                            Message = $"Rất tiếc! Ghế [{string.Join(", ", bookedSeats)}] vừa được người khác đặt trước. Vui lòng chọn ghế khác!"
                        };
                    }

                    var createdTicketCodes = await TicketService.AllocateTicketCodesAsync(db, normalizedSeats.Count);

                    // 2. Tính tiền và khuyến mãi
                    decimal unitPrice = route.BasePrice > 0 ? route.BasePrice : 200000m;

                    // Giá từng ghế theo đúng sơ đồ ghế (cabin VIP, tầng 2...) để tổng tiền khớp màn hình đặt vé
                    var seatPriceByCode = SeatMapService.GenerateSeatTemplate(
                            SeatMapService.DetermineLayoutType(vehicle.VehicleType, vehicle.TotalSeats),
                            vehicle.TotalSeats,
                            unitPrice)
                        .ToDictionary(s => s.SeatCode.Trim().ToUpperInvariant(), s => s.FinalPrice, StringComparer.OrdinalIgnoreCase);

                    var seatBasePrices = normalizedSeats
                        .Select(seat => Math.Round(
                            seatPriceByCode.TryGetValue(seat, out var price) ? price : unitPrice,
                            2, MidpointRounding.AwayFromZero))
                        .ToList();
                    decimal subTotal = seatBasePrices.Sum();
                    var promoResult = await VerifyPromotionAsync(request.PromotionCode, subTotal, request.AccountId);
                    string? appliedPromoCode = promoResult.IsValid && promoResult.DiscountAmount > 0
                        ? promoResult.PromotionCode
                        : null;

                    // Chia giảm giá đều cho từng ghế, làm tròn 2 chữ số; phần dư dồn vào ghế cuối
                    // để tổng Price từng vé lưu DB luôn khớp đúng FinalAmount
                    int seatCount = seatBasePrices.Count;
                    decimal seatDiscountShare = Math.Round(promoResult.DiscountAmount / seatCount, 2, MidpointRounding.AwayFromZero);
                    var seatDiscounts = new decimal[seatCount];
                    decimal remainingDiscount = promoResult.DiscountAmount;
                    for (int i = 0; i < seatCount; i++)
                    {
                        decimal wanted = (i == seatCount - 1) ? remainingDiscount : Math.Min(seatDiscountShare, remainingDiscount);
                        decimal applied = Math.Min(wanted, seatBasePrices[i]);
                        seatDiscounts[i] = applied;
                        remainingDiscount -= applied;
                    }
                    // Ghế giá thấp không bị giảm lố dưới 0: dồn phần còn thiếu sang các ghế còn dư địa
                    for (int i = 0; i < seatCount && remainingDiscount > 0; i++)
                    {
                        decimal extra = Math.Min(seatBasePrices[i] - seatDiscounts[i], remainingDiscount);
                        seatDiscounts[i] += extra;
                        remainingDiscount -= extra;
                    }

                    var createdTickets = new List<Ticket>();

                    for (int i = 0; i < seatCount; i++)
                    {
                        string seat = normalizedSeats[i];
                        string ticketCode = createdTicketCodes[i];

                        decimal seatFinalPrice = seatBasePrices[i] - seatDiscounts[i];

                        var newTicket = new Ticket
                        {
                            TicketCode = ticketCode,
                            CustomerName = request.CustomerName.Trim(),
                            CustomerPhone = request.CustomerPhone.Trim(),
                            CustomerEmail = string.IsNullOrWhiteSpace(request.CustomerEmail) ? null : request.CustomerEmail.Trim(),
                            SeatNumber = seat,
                            Price = seatFinalPrice,
                            DepartureTime = request.DepartureTime,
                            PaymentStatus = string.IsNullOrWhiteSpace(request.PaymentStatus) ? "Paid" : request.PaymentStatus,
                            TicketStatus = "Booked",
                            RouteId = route.Id,
                            VehicleId = vehicle.Id,
                            AccountId = request.AccountId,
                            PromotionCode = appliedPromoCode,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = request.CustomerName.Trim()
                        };

                        db.Tickets.Add(newTicket);
                        createdTickets.Add(newTicket);
                    }

                    // Lưu các vé
                    await db.SaveChangesAsync();

                    // 3. Ghi vết Audit Log
                    try
                    {
                        var auditLog = new AuditLog
                        {
                            Action = "Thêm",
                            EntityName = "Vé xe",
                            RecordId = createdTickets.First().Id.ToString(),
                            UserId = request.AccountId,
                            Username = request.CustomerName.Trim(),
                            Role = "Khách hàng",
                            OldValues = null,
                            NewValues = $"Đặt {createdTickets.Count} vé ({string.Join(", ", normalizedSeats)}) cho khách {request.CustomerName} - SĐT: {request.CustomerPhone}. Tổng: {promoResult.FinalTotal:N0} VNĐ",
                            Timestamp = DateTime.UtcNow,
                            Details = $"Mã vé: {string.Join(", ", createdTicketCodes)}"
                        };
                        db.AuditLogs.Add(auditLog);
                        await db.SaveChangesAsync();
                    }
                    catch
                    {
                        // Audit log không làm đổ transaction chính nếu có lỗi phụ
                    }

                    await transaction.CommitAsync();

                    return new BookingResultDto
                    {
                        Success = true,
                        Message = $"Đặt {createdTickets.Count} vé thành công! Mã: {string.Join(", ", createdTicketCodes)}",
                        CreatedTicketIds = createdTickets.Select(t => t.Id).ToList(),
                        CreatedTicketCodes = createdTicketCodes,
                        TotalAmount = subTotal,
                        DiscountAmount = promoResult.DiscountAmount,
                        FinalAmount = promoResult.FinalTotal
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new BookingResultDto
                    {
                        Success = false,
                        Message = $"Lỗi hệ thống khi đặt vé: {ex.Message}"
                    };
                }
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
        /// Hủy vé đang ở trạng thái Pending khi khách hàng hủy giao dịch thanh toán
        /// </summary>
        public async Task<bool> CancelPendingTicketsAsync(List<int> ticketIds, string reason = "Hủy thanh toán")
        {
            var paymentService = new PaymentService(CreateContext());
            return await paymentService.CancelPendingPaymentTicketsAsync(ticketIds, reason);
        }

        /// <summary>
        /// Lấy chi tiết vé phục vụ in ấn và xuất PDF nhúng mã QR
        /// </summary>
        public async Task<List<TicketReceiptDto>> GetTicketReceiptsAsync(List<int> ticketIds)
        {
            var db = CreateContext();
            try
            {
                var tickets = await db.Tickets
                    .Include(t => t.Route)
                    .ThenInclude(r => r!.Stations)
                    .Include(t => t.Vehicle)
                    .Include(t => t.Account)
                    .Where(t => ticketIds.Contains(t.Id))
                    .ToListAsync();

                var result = new List<TicketReceiptDto>();

                foreach (var t in tickets)
                {
                    string routeName = t.Route?.RouteName ?? "Tuyến liên tỉnh";
                    string routeCode = t.Route?.RouteCode ?? "HN-DN-01";
                    string plate = t.Vehicle?.LicensePlate ?? "29B-123.45";
                    string vType = t.Vehicle?.VehicleType ?? "Giường nằm 24 chỗ";
                    string depStation = t.Route?.Stations?.FirstOrDefault()?.StationName ?? "";
                    string arrStation = t.Route?.Stations?.LastOrDefault()?.StationName ?? "";

                    // Nếu Route chưa liên kết bảng trung gian trạm hoặc trạm rỗng, lấy chính xác từ tên tuyến trong DB (VD: Hà Nội - Đà Nẵng)
                    if (string.IsNullOrWhiteSpace(depStation) || depStation == "Bến xe xuất phát")
                    {
                        if (!string.IsNullOrWhiteSpace(routeName) && routeName.Contains('-'))
                        {
                            var parts = routeName.Split('-');
                            depStation = parts[0].Trim();
                            arrStation = parts.Length > 1 ? parts[1].Split('(')[0].Trim() : "Bến xe đến";
                        }
                        else
                        {
                            depStation = "Bến xe trung tâm";
                            arrStation = "Bến xe đến";
                        }
                    }
                    string staff = t.Account?.FullName ?? "Nhân viên bán vé";

                    int floor = 1;
                    if (t.SeatNumber.StartsWith("B", StringComparison.OrdinalIgnoreCase)) floor = 2;
                    else if (t.SeatNumber.StartsWith("P", StringComparison.OrdinalIgnoreCase) && int.TryParse(t.SeatNumber.Substring(1), out int pNum) && pNum > 16) floor = 2;

                    // Mã QR tối giản chỉ chứa mã vé 6 ký tự để tạo ma trận QR Version 1 (21x21) cực thưa và dễ quét
                    string qrData = t.TicketCode;

                    result.Add(new TicketReceiptDto
                    {
                        TicketId = t.Id,
                        TicketCode = t.TicketCode,
                        CustomerName = t.CustomerName,
                        CustomerPhone = t.CustomerPhone,
                        CustomerEmail = t.CustomerEmail ?? t.Account?.Email,
                        RouteName = routeName,
                        RouteCode = routeCode,
                        LicensePlate = plate,
                        VehicleType = vType,
                        SeatNumber = t.SeatNumber,
                        Floor = floor,
                        DepartureTime = t.DepartureTime,
                        DepartureStation = depStation,
                        ArrivalStation = arrStation,
                        OriginalPrice = t.Price,
                        DiscountAmount = 0,
                        FinalPrice = t.Price,
                        PaymentStatus = t.PaymentStatus,
                        TicketStatus = t.TicketStatus,
                        BookingTime = t.CreatedAt.ToLocalTime(),
                        StaffName = staff,
                        QrCodeContent = qrData
                    });
                }

                return result;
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
        /// Tìm kiếm chuyến xe khả dụng theo đa tiêu chí (từ khóa tuyến/xe/trạm, ngày đi, khoảng giá)
        /// </summary>
        public async Task<List<AvailableTripDto>> SearchAvailableTripsAsync(TripSearchCriteriaDto criteria)
        {
            var db = CreateContext();
            try
            {
                var query = db.Schedules
                    .Include(s => s.Route)
                    .ThenInclude(r => r!.Stations)
                    .Include(s => s.Vehicle)
                    .Where(s => !s.IsDeleted && s.Status == "Scheduled");

                // Lọc theo giờ hiện tại + 30 phút đệm: ẩn chuyến đã quá giờ hoặc sắp khởi hành
                // (biến cục bộ, không dùng DateTime.Now trực tiếp trong LINQ vì EF có thể dịch
                // sang GETDATE() theo múi giờ server, lệch giờ Việt Nam)
                DateTime minDeparture = DateTime.Now.AddMinutes(MinMinutesBeforeDeparture);
                query = query.Where(s => s.DepartureTime > minDeparture);

                if (criteria.RouteId.HasValue && criteria.RouteId.Value > 0)
                {
                    query = query.Where(s => s.RouteId == criteria.RouteId.Value);
                }

                if (criteria.DepartureDate.HasValue)
                {
                    var fromLocal = criteria.DepartureDate.Value.Date;
                    var toLocal = criteria.DepartureDate.Value.Date.AddDays(1);
                    query = query.Where(s => s.DepartureTime >= fromLocal && s.DepartureTime < toLocal);
                }

                if (criteria.MinPrice.HasValue && criteria.MinPrice.Value > 0)
                {
                    query = query.Where(s => s.Route != null && s.Route.BasePrice >= criteria.MinPrice.Value);
                }

                if (criteria.MaxPrice.HasValue && criteria.MaxPrice.Value > 0)
                {
                    query = query.Where(s => s.Route != null && s.Route.BasePrice <= criteria.MaxPrice.Value);
                }

                if (!string.IsNullOrWhiteSpace(criteria.Keyword))
                {
                    string kw = criteria.Keyword.Trim().ToLower();
                    query = query.Where(s =>
                        (s.Route != null && (s.Route.RouteName.ToLower().Contains(kw) || s.Route.RouteCode.ToLower().Contains(kw))) ||
                        (s.Vehicle != null && (s.Vehicle.LicensePlate.ToLower().Contains(kw) || s.Vehicle.VehicleType.ToLower().Contains(kw))) ||
                        s.ScheduleCode.ToLower().Contains(kw) ||
                        (s.Route != null && s.Route.Stations.Any(st => st.StationName.ToLower().Contains(kw) || st.City.ToLower().Contains(kw))));
                }

                var schedules = await query
                    .OrderBy(s => s.DepartureTime)
                    .ToListAsync();

                var result = new List<AvailableTripDto>();

                foreach (var s in schedules)
                {
                    var hourStart = new DateTime(s.DepartureTime.Year, s.DepartureTime.Month, s.DepartureTime.Day, s.DepartureTime.Hour, 0, 0, s.DepartureTime.Kind);
                    var hourEnd = hourStart.AddHours(1);
                    int bookedCount = await db.Tickets
                        .CountAsync(t => !t.IsDeleted &&
                                         t.RouteId == s.RouteId &&
                                         t.VehicleId == s.VehicleId &&
                                         t.DepartureTime >= hourStart &&
                                         t.DepartureTime < hourEnd &&
                                         t.TicketStatus != "Cancelled");

                    int total = s.Vehicle?.TotalSeats ?? 40;
                    int avail = Math.Max(0, total - bookedCount);

                    result.Add(new AvailableTripDto
                    {
                        ScheduleId = s.Id,
                        ScheduleCode = s.ScheduleCode,
                        RouteId = s.RouteId,
                        RouteCode = s.Route?.RouteCode ?? "—",
                        RouteName = s.Route?.RouteName ?? "—",
                        VehicleId = s.VehicleId,
                        LicensePlate = s.Vehicle?.LicensePlate ?? "—",
                        VehicleType = s.Vehicle?.VehicleType ?? "—",
                        TotalSeats = total,
                        BookedSeats = bookedCount,
                        AvailableSeats = avail,
                        BasePrice = s.Route?.BasePrice ?? 0m,
                        DepartureTime = s.DepartureTime,
                        EstimatedArrivalTime = s.EstimatedArrivalTime
                    });
                }

                return result;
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

