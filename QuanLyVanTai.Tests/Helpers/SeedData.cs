using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.Tests.Helpers
{
    /// <summary>
    /// Seed data mẫu cho unit tests — dùng chung để tránh lặp code trong từng test class.
    /// </summary>
    public static class SeedData
    {
        /// <summary>
        /// Seed 2 trạm, 1 tuyến (liên kết với 2 trạm), 1 phương tiện gán tuyến, 1 phương tiện tự do.
        /// </summary>
        public static async Task SeedBasicAsync(AppDbContext db)
        {
            var stationA = new Station
            {
                Id = 1, StationCode = "BX-HN", StationName = "Bến xe Mỹ Đình",
                Address = "Phạm Hùng, Nam Từ Liêm", City = "Hà Nội", Status = "Active"
            };
            var stationB = new Station
            {
                Id = 2, StationCode = "BX-DN", StationName = "Bến xe Đà Nẵng",
                Address = "Điện Biên Phủ, Thanh Khê", City = "Đà Nẵng", Status = "Active"
            };

            var route = new Route
            {
                Id = 1, RouteCode = "HN-DN-01", RouteName = "Hà Nội - Đà Nẵng",
                DistanceKm = 764, EstimatedHours = 14, BasePrice = 350000, Status = "Active"
            };
            route.Stations.Add(stationA);
            route.Stations.Add(stationB);

            var vehicleAssigned = new Vehicle
            {
                Id = 1, LicensePlate = "29B-12345", VehicleType = "Giường nằm 34 chỗ",
                TotalSeats = 34, Manufacturer = "Thaco", Status = "Ready", RouteId = 1
            };
            var vehicleFree = new Vehicle
            {
                Id = 2, LicensePlate = "51A-99999", VehicleType = "Giường nằm 24 chỗ",
                TotalSeats = 24, Manufacturer = "Hyundai", Status = "Ready", RouteId = null
            };

            db.Stations.AddRange(stationA, stationB);
            db.Routes.Add(route);
            db.Vehicles.AddRange(vehicleAssigned, vehicleFree);
            await db.SaveChangesAsync();
        }

        /// <summary>Seed 4 mã khuyến mãi tiêu chuẩn, khoảng ngày rộng để test không phụ thuộc ngày chạy.</summary>
        public static async Task SeedPromotionsAsync(AppDbContext db)
        {
            db.Promotions.AddRange(
                new Promotion
                {
                    Code = "TET2026", Name = "Giảm 20% vé Tết", DiscountType = "Giảm giá %",
                    DiscountValue = "20%", StartDate = new DateTime(2020, 1, 1), EndDate = new DateTime(2099, 12, 31),
                    Status = "Đang áp dụng", MaxDiscount = 300000m
                },
                new Promotion
                {
                    Code = "VIP10", Name = "Khách hàng thân thiết - Giảm 10%", DiscountType = "Giảm giá %",
                    DiscountValue = "10%", StartDate = new DateTime(2020, 1, 1), EndDate = new DateTime(2099, 12, 31),
                    Status = "Đang áp dụng"
                },
                new Promotion
                {
                    Code = "GIAM50K", Name = "Giảm trực tiếp 50.000 VNĐ", DiscountType = "Giảm giá tiền",
                    DiscountValue = "50.000", StartDate = new DateTime(2020, 1, 1), EndDate = new DateTime(2099, 12, 31),
                    Status = "Đang áp dụng", MinSubTotal = 150000m
                },
                new Promotion
                {
                    Code = "CHAOBANMOI", Name = "Chào bạn mới - Giảm 15%", DiscountType = "Giảm giá %",
                    DiscountValue = "15%", StartDate = new DateTime(2020, 1, 1), EndDate = new DateTime(2099, 12, 31),
                    Status = "Đang áp dụng"
                });
            await db.SaveChangesAsync();
        }

        /// <summary>Seed thêm 1 xe đang chạy (InTransit) để test delete rule.</summary>
        public static async Task SeedInTransitVehicleAsync(AppDbContext db)
        {
            db.Vehicles.Add(new Vehicle
            {
                Id = 3, LicensePlate = "30A-77777", VehicleType = "Giường nằm 22 chỗ + WC",
                TotalSeats = 22, Status = "InTransit", RouteId = 1
            });
            await db.SaveChangesAsync();
        }
    }
}
