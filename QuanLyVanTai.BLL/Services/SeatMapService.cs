using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    /// <summary>
    /// Service sinh cấu trúc sơ đồ ghế & truy vấn tình trạng đặt chỗ theo loại xe và chuyến
    /// </summary>
    public class SeatMapService
    {
        private readonly AppDbContext? _injectedContext;

        public SeatMapService() { }

        public SeatMapService(AppDbContext context)
        {
            _injectedContext = context;
        }

        private AppDbContext CreateContext() => _injectedContext ?? new AppDbContext();
        private bool ShouldDisposeContext => _injectedContext == null;

        /// <summary>
        /// Xác định loại layout dựa trên số chỗ
        /// </summary>
        public static VehicleLayoutType DetermineLayoutType(string? vehicleType, int totalSeats)
        {
            var info = VehicleTypeCatalog.FindByName(vehicleType) ?? VehicleTypeCatalog.FindBySeats(totalSeats);
            if (info != null) return info.LayoutType;

            return VehicleLayoutType.Sleeper24; // Fallback cho loại chưa hỗ trợ
        }

        /// <summary>
        /// Layout xe 2 tầng (giường nằm)
        /// </summary>
        public static bool IsSleeperLayout(VehicleLayoutType layoutType)
            => layoutType is VehicleLayoutType.Sleeper22WC
                or VehicleLayoutType.Sleeper24
                or VehicleLayoutType.Sleeper32WC
                or VehicleLayoutType.Sleeper34;

        /// <summary>
        /// Tạo danh sách ghế theo loại layout phương tiện
        /// </summary>
        public static List<SeatVisualItem> GenerateSeatTemplate(VehicleLayoutType layoutType, int totalSeats, decimal basePrice)
        {
            var seats = new List<SeatVisualItem>();

            switch (layoutType)
            {
                case VehicleLayoutType.Sleeper22WC:
                    // Giường nằm 22 chỗ + WC: 2 tầng, mỗi tầng 11 giường
                    // 5 hàng đầu 2 dãy (Cột 1, 4); hàng 6 chỉ còn Cột 1 (Cột 4 tầng 1 là WC)
                    for (int floor = 1; floor <= 2; floor++)
                    {
                        string prefix = (floor == 1) ? "A" : "B";
                        decimal floorPrice = (floor == 1) ? basePrice : (basePrice * 0.95m);
                        int gCount = 1;

                        for (int r = 1; r <= 6; r++)
                        {
                            seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 1, FinalPrice = floorPrice, Description = $"Giường tầng {floor} trái" }); gCount++;

                            if (r <= 5)
                            {
                                seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 4, FinalPrice = floorPrice, Description = $"Giường tầng {floor} phải" }); gCount++;
                            }
                        }
                    }
                    break;

                case VehicleLayoutType.Sleeper24:
                    // Giường nằm 24 chỗ: 6 hàng, 2 dãy (Cột 1, 4), 2 tầng
                    for (int floor = 1; floor <= 2; floor++)
                    {
                        int startNum = (floor == 1) ? 1 : 13;
                        decimal cabinPrice = (floor == 1) ? (basePrice * 1.3m) : (basePrice * 1.25m);

                        for (int r = 1; r <= 6; r++)
                        {
                            int pLeft = startNum + (r - 1) * 2;
                            int pRight = pLeft + 1;

                            seats.Add(new SeatVisualItem { SeatCode = $"P{pLeft:D2}", Floor = floor, Row = r, Column = 1, FinalPrice = cabinPrice, Description = $"Cabin VIP Tầng {floor} Trái" });
                            seats.Add(new SeatVisualItem { SeatCode = $"P{pRight:D2}", Floor = floor, Row = r, Column = 4, FinalPrice = cabinPrice, Description = $"Cabin VIP Tầng {floor} Phải" });
                        }
                    }
                    break;

                case VehicleLayoutType.Sleeper32WC:
                    // Giường nằm 32 chỗ + WC: 2 tầng, mỗi tầng 16 giường
                    // Hàng 1 (Cột 1, 5). Hàng 2->5 (Cột 1, 3, 5). Hàng 6 (Cột 1, 5 — Cột 3 tầng 1 là WC)
                    for (int floor = 1; floor <= 2; floor++)
                    {
                        string prefix = (floor == 1) ? "A" : "B";
                        decimal floorPrice = (floor == 1) ? basePrice : (basePrice * 0.95m);
                        int gCount = 1;

                        for (int r = 1; r <= 6; r++)
                        {
                            // Trái
                            seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 1, FinalPrice = floorPrice, Description = $"Giường tầng {floor} trái" }); gCount++;

                            // Giữa (hàng 2->5)
                            if (r > 1 && r <= 5)
                            {
                                seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 3, FinalPrice = floorPrice, Description = $"Giường tầng {floor} giữa" }); gCount++;
                            }

                            // Phải
                            seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 5, FinalPrice = floorPrice, Description = $"Giường tầng {floor} phải" }); gCount++;
                        }
                    }
                    break;

                case VehicleLayoutType.Sleeper34:
                    // Giường nằm 34 chỗ (hàng giữa lùi xuống 1)
                    // Hàng 1 (Cột 1, 5). Hàng 2->6 (Cột 1,3,5). Tổng 17 chỗ mỗi tầng.
                    for (int floor = 1; floor <= 2; floor++)
                    {
                        string prefix = (floor == 1) ? "A" : "B";
                        decimal floorPrice = (floor == 1) ? basePrice : (basePrice * 0.95m);
                        int gCount = 1;

                        for (int r = 1; r <= 6; r++)
                        {
                            // Trái
                            seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 1, FinalPrice = floorPrice, Description = $"Giường tầng {floor} trái" }); gCount++;
                            
                            // Giữa (Lùi 1 hàng, tức là không có ở hàng 1)
                            if (r > 1)
                            {
                                seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 3, FinalPrice = floorPrice, Description = $"Giường tầng {floor} giữa" }); gCount++;
                            }
                            
                            // Phải
                            seats.Add(new SeatVisualItem { SeatCode = $"{prefix}{gCount:D2}", Floor = floor, Row = r, Column = 5, FinalPrice = floorPrice, Description = $"Giường tầng {floor} phải" }); gCount++;
                        }
                    }
                    break;
            }

            return seats;
        }

        /// <summary>
        /// Tạo danh sách tiện ích cố định (WC) theo loại layout — không tính vào số ghế/giường
        /// </summary>
        public static List<VehicleFacilityItem> GenerateFacilityTemplate(VehicleLayoutType layoutType)
        {
            var facilities = new List<VehicleFacilityItem>();

            switch (layoutType)
            {
                case VehicleLayoutType.Sleeper22WC:
                    facilities.Add(new VehicleFacilityItem { Label = "WC", Floor = 1, Row = 6, Column = 4 });
                    break;

                case VehicleLayoutType.Sleeper32WC:
                    facilities.Add(new VehicleFacilityItem { Label = "WC", Floor = 1, Row = 6, Column = 3 });
                    break;
            }

            return facilities;
        }

        /// <summary>
        /// Lấy sơ đồ ghế hoàn chỉnh cho chuyến xe, đồng thời đánh dấu các ghế đã bán từ CSDL
        /// </summary>
        public async Task<VehicleSeatMapDto> GetVehicleSeatMapAsync(int vehicleId, DateTime departureTime, decimal basePrice = 250000)
        {
            var db = CreateContext();
            try
            {
                var vehicle = await db.Vehicles
                    .AsNoTracking()
                    .Include(v => v.Route)
                    .FirstOrDefaultAsync(v => v.Id == vehicleId);

                string vehicleType = vehicle?.VehicleType ?? "Giường nằm 24 chỗ";
                string licensePlate = vehicle?.LicensePlate ?? "Chưa gán xe";
                int totalSeats = vehicle?.TotalSeats ?? 24;

                if (vehicle?.Route != null && vehicle.Route.BasePrice > 0)
                {
                    basePrice = vehicle.Route.BasePrice;
                }

                var layoutType = DetermineLayoutType(vehicleType, totalSeats);
                var seatTemplate = GenerateSeatTemplate(layoutType, totalSeats, basePrice);
                var facilityTemplate = GenerateFacilityTemplate(layoutType);

                var hourStart = new DateTime(departureTime.Year, departureTime.Month, departureTime.Day, departureTime.Hour, 0, 0, departureTime.Kind);
                var hourEnd = hourStart.AddHours(1);

                // Tìm các vé đã đặt hoặc đang giữ chỗ trên chuyến này (cùng VehicleId, cùng khung giờ, trạng thái khác Cancelled)
                var activeTickets = await db.Tickets
                    .AsNoTracking()
                    .Where(t => t.VehicleId == vehicleId &&
                                t.DepartureTime >= hourStart &&
                                t.DepartureTime < hourEnd &&
                                t.TicketStatus != "Cancelled")
                    .Select(t => new { Seat = t.SeatNumber, t.PaymentStatus })
                    .ToListAsync();

                var seatStateMap = new Dictionary<string, SeatState>(StringComparer.OrdinalIgnoreCase);
                foreach (var t in activeTickets)
                {
                    string code = t.Seat.Trim().ToUpperInvariant();
                    bool isPending = string.Equals(t.PaymentStatus, "Pending", StringComparison.OrdinalIgnoreCase);
                    // Nếu có cả Paid và Pending (dữ liệu lệch cũ), ưu tiên hiển thị Booked
                    if (!seatStateMap.TryGetValue(code, out var existing) || (existing == SeatState.Holding && !isPending))
                    {
                        seatStateMap[code] = isPending ? SeatState.Holding : SeatState.Booked;
                    }
                }

                // Đánh dấu trạng thái ghế
                foreach (var seat in seatTemplate)
                {
                    string code = seat.SeatCode.Trim().ToUpperInvariant();
                    seat.State = seatStateMap.TryGetValue(code, out var state) ? state : SeatState.Available;
                }

                int floors = IsSleeperLayout(layoutType) ? 2 : 1;
                int maxRow = seatTemplate.Any() ? seatTemplate.Max(s => s.Row) : 6;
                int maxCol = seatTemplate.Any() ? seatTemplate.Max(s => s.Column) : 5;

                return new VehicleSeatMapDto
                {
                    VehicleId = vehicleId,
                    LicensePlate = licensePlate,
                    VehicleType = vehicleType,
                    TotalSeats = totalSeats,
                    LayoutType = layoutType,
                    TotalFloors = floors,
                    RowsPerFloor = maxRow,
                    ColumnsPerFloor = maxCol,
                    BasePrice = basePrice,
                    Seats = seatTemplate,
                    Facilities = facilityTemplate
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
    }
}
