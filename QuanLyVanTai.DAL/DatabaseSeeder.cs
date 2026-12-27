using Core.Helpers;
using Core.Logging;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.DAL
{
    public static class DatabaseSeeder
    {
        public static void SeedSampleData(AppDbContext db)
        {
            try
            {
                // 1. Seed Trạm dừng nếu chưa có
                if (!db.Stations.Any())
                {
                    var stations = new List<Station>
                    {
                        new Station { StationCode = "BX-MYDINH", StationName = "Bến xe Mỹ Đình", Address = "Số 20 Phạm Hùng, Nam Từ Liêm", City = "Hà Nội", Status = "Active" },
                        new Station { StationCode = "BX-GIAPBAT", StationName = "Bến xe Giáp Bát", Address = "Km6 Giải Phóng, Hoàng Mai", City = "Hà Nội", Status = "Active" },
                        new Station { StationCode = "BX-DANANG", StationName = "Bến xe Trung tâm Đà Nẵng", Address = "Tôn Đức Thắng, Liên Chiểu", City = "Đà Nẵng", Status = "Active" },
                        new Station { StationCode = "BX-MIENDONG", StationName = "Bến xe Miền Đông mới", Address = "501 Hoàng Hữu Nam, TP. Thủ Đức", City = "TP. Hồ Chí Minh", Status = "Active" },
                        new Station { StationCode = "BX-DALAT", StationName = "Bến xe Liên tỉnh Đà Lạt", Address = "Số 1 Tô Hiến Thành, P.3", City = "Lâm Đồng", Status = "Active" },
                        new Station { StationCode = "BX-NIEMNGHIA", StationName = "Bến xe Niệm Nghĩa", Address = "Trần Nguyên Hãn, Lê Chân", City = "Hải Phòng", Status = "Active" }
                    };
                    db.Stations.AddRange(stations);
                    db.SaveChanges();
                }

                // 2. Seed Xe khách nếu chưa có
                if (!db.Vehicles.Any())
                {
                    var vehicles = new List<Vehicle>
                    {
                        new Vehicle { LicensePlate = "29B-123.45", VehicleType = "Giường nằm 22 chỗ + WC", TotalSeats = 22, Status = "Ready" },
                        new Vehicle { LicensePlate = "29B-678.90", VehicleType = "Giường nằm 24 chỗ", TotalSeats = 24, Status = "Ready" },
                        new Vehicle { LicensePlate = "43B-555.88", VehicleType = "Giường nằm 32 chỗ + WC", TotalSeats = 32, Status = "Ready" },
                        new Vehicle { LicensePlate = "51B-999.66", VehicleType = "Giường nằm 34 chỗ", TotalSeats = 34, Status = "Ready" }
                    };
                    db.Vehicles.AddRange(vehicles);
                    db.SaveChanges();
                }

                // 3. Seed Tuyến xe nếu chưa có
                if (!db.Routes.Any())
                {
                    var routes = new List<Route>
                    {
                        new Route
                        {
                            RouteCode = "HN-DN-01",
                            RouteName = "Hà Nội - Đà Nẵng (Cao tốc Bắc Nam)",
                            DistanceKm = 760m,
                            EstimatedHours = 14.5m,
                            BasePrice = 380000m,
                            Status = "Active"
                        },
                        new Route
                        {
                            RouteCode = "HN-SG-01",
                            RouteName = "Hà Nội - TP. Hồ Chí Minh (Xuyên Việt)",
                            DistanceKm = 1720m,
                            EstimatedHours = 32.0m,
                            BasePrice = 750000m,
                            Status = "Active"
                        },
                        new Route
                        {
                            RouteCode = "SG-DL-01",
                            RouteName = "TP. Hồ Chí Minh - Đà Lạt",
                            DistanceKm = 305m,
                            EstimatedHours = 6.5m,
                            BasePrice = 280000m,
                            Status = "Active"
                        },
                        new Route
                        {
                            RouteCode = "HN-HP-01",
                            RouteName = "Hà Nội - Hải Phòng (Cao tốc 5B)",
                            DistanceKm = 120m,
                            EstimatedHours = 1.8m,
                            BasePrice = 120000m,
                            Status = "Active"
                        },
                        new Route
                        {
                            RouteCode = "SG-VT-01",
                            RouteName = "TP. Hồ Chí Minh - Vũng Tàu",
                            DistanceKm = 95m,
                            EstimatedHours = 2.0m,
                            BasePrice = 150000m,
                            Status = "Active"
                        }
                    };
                    db.Routes.AddRange(routes);
                    db.SaveChanges();
                }

                // 4. Seed Tài xế nếu chưa có
                if (!db.Drivers.Any())
                {
                    var drivers = new List<Driver>
                    {
                        new Driver { DriverCode = "TX-001", FullName = "Nguyễn Văn Hùng", PhoneNumber = "0901234567", LicenseNumber = "012345678901", LicenseClass = "E", LicenseExpiryDate = new DateTime(2030, 12, 31), Status = "Active", CreatedBy = "System" },
                        new Driver { DriverCode = "TX-002", FullName = "Trần Minh Tâm", PhoneNumber = "0912345678", LicenseNumber = "012345678902", LicenseClass = "D", LicenseExpiryDate = new DateTime(2029, 6, 30), Status = "Active", CreatedBy = "System" },
                        new Driver { DriverCode = "TX-003", FullName = "Lê Quang Dũng", PhoneNumber = "0923456789", LicenseNumber = "012345678903", LicenseClass = "D", LicenseExpiryDate = new DateTime(2028, 3, 15), Status = "Active", CreatedBy = "System" },
                        new Driver { DriverCode = "TX-004", FullName = "Phạm Văn Sơn", PhoneNumber = "0934567890", LicenseNumber = "012345678904", LicenseClass = "E", LicenseExpiryDate = new DateTime(2031, 9, 20), Status = "Active", CreatedBy = "System" },
                        // TX-005 đang nghỉ phép -> dùng để kiểm tra việc lọc tài xế khả dụng khi phân công
                        new Driver { DriverCode = "TX-005", FullName = "Hoàng Đức Long", PhoneNumber = "0945678901", LicenseNumber = "012345678905", LicenseClass = "C", LicenseExpiryDate = new DateTime(2027, 11, 1), Status = "OnLeave", CreatedBy = "System" }
                    };
                    db.Drivers.AddRange(drivers);
                    db.SaveChanges();
                }

                // 5. Seed Lịch trình (Schedule) kèm Phân công tài xế (DriverAssignment)
                //    Dữ liệu trải đều 3 trạng thái (Completed / InProgress / Scheduled) để test bộ lọc.
                {
                    // Chỉ dọn các chuyến do seeder tạo (CreatedBy = "System") để làm mới dữ liệu demo
                    // theo ngày hiện tại; lịch trình người dùng tự tạo được giữ nguyên qua các lần mở app.
                    if (db.Schedules.Any(s => s.CreatedBy == "System"))
                    {
                        db.Schedules.Where(s => s.CreatedBy == "System").ExecuteDelete();
                        db.SaveChanges();
                    }

                    var now = DateTime.Now;
                    var today = now.Date;

                    // Khoảng cách tối thiểu giữa 2 chuyến của cùng xe / cùng tài xế
                    // (đến dự kiến + thời gian quay đầu) để không xếp chồng giờ
                    const int TurnaroundMinutes = 60;

                    var routes = db.Routes.ToDictionary(r => r.RouteCode);
                    var vehicles = db.Vehicles.ToDictionary(v => v.LicensePlate);
                    var drivers = db.Drivers.ToDictionary(d => d.DriverCode);
                    var created = new List<Schedule>();

                    // Trả về null nếu thiếu Tuyến/Xe tương ứng hoặc xe đang bận lịch khác
                    // chồng giờ (dữ liệu seed/nhập tay) để chặn việc seed thiếu dữ liệu/xung đột.
                    Schedule? BuildSchedule(string code, string routeCode, string licensePlate,
                                            DateTime departure, string status, string? notes)
                    {
                        if (!routes.TryGetValue(routeCode, out var route)) return null;
                        if (!vehicles.TryGetValue(licensePlate, out var vehicle)) return null;

                        var arrival = departure.AddHours((double)route.EstimatedHours);
                        var windowStart = departure.AddMinutes(-TurnaroundMinutes);
                        var windowEnd = arrival.AddMinutes(TurnaroundMinutes);

                        bool vehicleBusy =
                            created.Any(s => s.VehicleId == vehicle.Id &&
                                             s.DepartureTime < windowEnd && windowStart < s.EstimatedArrivalTime) ||
                            db.Schedules.Any(s => !s.IsDeleted && s.VehicleId == vehicle.Id &&
                                                  s.DepartureTime < windowEnd && windowStart < s.EstimatedArrivalTime);
                        if (vehicleBusy) return null;

                        // Toàn hệ thống thống nhất lưu giờ địa phương (local wall-clock) cho Schedule và Ticket
                        var schedule = new Schedule
                        {
                            ScheduleCode = code,
                            RouteId = route.Id,
                            VehicleId = vehicle.Id,
                            DepartureTime = departure,
                            EstimatedArrivalTime = arrival,
                            ActualArrivalTime = status == "Completed" ? arrival.AddMinutes(15) : null,
                            Status = status,
                            Notes = notes,
                            CreatedBy = "System"
                        };
                        created.Add(schedule);
                        return schedule;
                    }

                    void Assign(Schedule? schedule, string driverCode, string role)
                    {
                        if (schedule == null || !drivers.TryGetValue(driverCode, out var driver)) return;

                        var windowStart = schedule.DepartureTime.AddMinutes(-TurnaroundMinutes);
                        var windowEnd = schedule.EstimatedArrivalTime.AddMinutes(TurnaroundMinutes);

                        bool driverBusy =
                            created.Any(s => s != schedule &&
                                             s.DepartureTime < windowEnd && windowStart < s.EstimatedArrivalTime &&
                                             s.DriverAssignments.Any(a => a.DriverId == driver.Id)) ||
                            (from a in db.DriverAssignments
                             join s in db.Schedules on a.ScheduleId equals s.Id
                             where a.DriverId == driver.Id && !s.IsDeleted &&
                                   s.DepartureTime < windowEnd && windowStart < s.EstimatedArrivalTime
                             select a.Id).Any();
                        if (driverBusy) return;

                        schedule.DriverAssignments.Add(new DriverAssignment
                        {
                            DriverId = driver.Id,
                            Role = role,
                            AssignmentStatus = "Assigned",
                            CreatedBy = "System"
                        });
                    }

                    var yesterdayHaiPhong = BuildSchedule($"SCH-{today.AddDays(-1):yyyyMMdd}-001", "HN-HP-01", "29B-123.45", today.AddDays(-1).AddHours(7), "Completed", "Chạy đúng giờ");
                    var yesterdayVungTau  = BuildSchedule($"SCH-{today.AddDays(-1):yyyyMMdd}-002", "SG-VT-01", "51B-999.66", today.AddDays(-1).AddHours(13), "Completed", null);
                    var runningDaNang     = BuildSchedule($"SCH-{today:yyyyMMdd}-001", "HN-DN-01", "43B-555.88", now.AddHours(-3), "InProgress", "Đang trên đường");

                    // 3 chuyến "Scheduled" trong ngày hiện tại để màn hình đặt vé của khách hàng
                    // có chuyến hiển thị ngay; 1 chuyến +2 ngày để kiểm tra bộ lọc theo khoảng ngày.
                    // (Không thêm chuyến 43B-555.88 lúc 14:00 vì trùng giờ với chuyến đang chạy 43B-555.88.)
                    var todaySaiGon        = BuildSchedule($"SCH-{today:yyyyMMdd}-002", "HN-SG-01", "29B-678.90", today.AddHours(20), "Scheduled", "Chuyến tối đi Sài Gòn");
                    var todayVungTau       = BuildSchedule($"SCH-{today:yyyyMMdd}-003", "SG-VT-01", "51B-999.66", today.AddHours(8), "Scheduled", "Chuyến sáng đi Vũng Tàu");
                    var todayDaLat         = BuildSchedule($"SCH-{today:yyyyMMdd}-004", "SG-DL-01", "49B-222.33", today.AddHours(22), "Scheduled", "Chuyến đêm đi Đà Lạt");
                    var nextDayHaiPhong    = BuildSchedule($"SCH-{today.AddDays(2):yyyyMMdd}-001", "HN-HP-01", "29B-123.45", today.AddDays(2).AddHours(6), "Scheduled", null);

                    Assign(yesterdayHaiPhong, "TX-001", "Primary");
                    Assign(yesterdayHaiPhong, "TX-002", "Secondary");
                    Assign(yesterdayVungTau, "TX-003", "Primary");
                    Assign(runningDaNang, "TX-004", "Primary");
                    Assign(todaySaiGon, "TX-001", "Primary");
                    Assign(todaySaiGon, "TX-003", "Secondary");
                    Assign(todayVungTau, "TX-002", "Primary");
                    Assign(todayDaLat, "TX-002", "Primary");
                    Assign(nextDayHaiPhong, "TX-002", "Primary");

                    var schedules = new[] { yesterdayHaiPhong, yesterdayVungTau, runningDaNang, todaySaiGon, todayVungTau, todayDaLat, nextDayHaiPhong }
                        .Where(s => s != null)
                        .Cast<Schedule>()
                        .ToList();

                    if (schedules.Count > 0)
                    {
                        db.Schedules.AddRange(schedules);
                        db.SaveChanges();
                    }
                }

                // 6. Seed tài khoản Khách hàng mẫu nếu chưa có.
                //    DatabaseInitializer cũng tạo tài khoản này nhưng chỉ chạy sau khi đăng nhập;
                //    đặt ở đây để tài khoản có sẵn ngay từ lúc khởi động ứng dụng.
                if (!db.Accounts.Any(a => a.Username == "khachhang"))
                {
                    string salt = SecurityHelper.GenerateSalt();

                    db.Accounts.Add(new Account
                    {
                        Username = "khachhang",
                        PasswordHash = SecurityHelper.HashPassword("khachhang123", salt),
                        PasswordSalt = salt,
                        FullName = "Khách Hàng Mẫu",
                        Email = "khachhang@vantai.com",
                        PhoneNumber = "0912345678",
                        Role = SystemRoles.Customer,
                        Status = "Active",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "System"
                    });
                    db.SaveChanges();
                }

                // 7. Gán tuyến phụ trách cho xe và chuẩn hóa dữ liệu phương tiện.
                //    Màn hình đặt vé của khách hàng chỉ liệt kê các xe có RouteId trùng với tuyến
                //    đã chọn, nên xe thiếu RouteId sẽ khiến mục "Chuyến xe" bị bỏ trống.
                var routeByCode = db.Routes.ToDictionary(r => r.RouteCode);
                var vehiclesByPlate = db.Vehicles.ToDictionary(v => v.LicensePlate);
                bool vehicleChanged = false;

                // 7a. Chuẩn hóa trạng thái xe về đúng bộ giá trị hợp lệ (Ready / InTransit / Maintenance).
                foreach (var vehicle in vehiclesByPlate.Values)
                {
                    if (vehicle.Status == "Active")
                    {
                        vehicle.Status = "Ready";
                        vehicleChanged = true;
                    }
                }

                // 7b. Gán tuyến phụ trách cho từng xe theo biển số.
                void AssignVehicleRoute(string licensePlate, string routeCode)
                {
                    if (vehiclesByPlate.TryGetValue(licensePlate, out var vehicle) &&
                        vehicle.RouteId == null &&
                        routeByCode.TryGetValue(routeCode, out var route))
                    {
                        vehicle.RouteId = route.Id;
                        vehicleChanged = true;
                    }
                }

                AssignVehicleRoute("29B-123.45", "HN-HP-01");
                AssignVehicleRoute("29B-678.90", "HN-SG-01");
                AssignVehicleRoute("43B-555.88", "HN-DN-01");
                AssignVehicleRoute("51B-999.66", "SG-VT-01");

                // 7c. Bổ sung xe cho tuyến chưa có xe phụ trách để mọi tuyến đều đặt vé được.
                if (routeByCode.TryGetValue("SG-DL-01", out var daLatRoute) &&
                    !vehiclesByPlate.ContainsKey("49B-222.33") &&
                    !vehiclesByPlate.Values.Any(v => v.RouteId == daLatRoute.Id))
                {
                    db.Vehicles.Add(new Vehicle
                    {
                        LicensePlate = "49B-222.33",
                        VehicleType = "Giường nằm 34 chỗ",
                        TotalSeats = 34,
                        Status = "Ready",
                        RouteId = daLatRoute.Id,
                        CreatedBy = "System"
                    });
                    vehicleChanged = true;
                }

                if (vehicleChanged)
                    db.SaveChanges();

                // 8. Cập nhật tọa độ GPS trạm dừng & liên kết trạm dừng vào tuyến xe (phục vụ Bản đồ Map API)
                SeedOrUpdateStationCoordinatesAndRoutes(db);

                // 9. Bơm bù lịch chạy cố định hằng ngày cho 14 ngày tới (sau bước 7 để xe đã có tuyến).
                SeedDailyTemplateSchedules(db);
            }
            catch (Exception ex)
            {
                // Không nuốt lỗi âm thầm: ghi log để phát hiện sớm trường hợp Database
                // chưa được Migration tạo bảng (lỗi "Invalid object name 'Stations'").
                LoggerService.Error(ex, "Lỗi khi nạp dữ liệu mẫu (seed data).");
            }
        }

        private const int DailyTemplateHorizonDays = 14;

        // Mẫu giờ chạy cố định mỗi ngày (tuyến ngắn 3–11 chuyến/ngày, tuyến dài 1–4 chuyến/ngày,
        // tổng 67 chuyến/ngày) — khớp @DailyTemplate trong Database/QuanLyVanTai_Data.sql để
        // các ngày seed bằng SQL và ngày app tự bơm giống nhau.
        private static readonly (string RouteCode, int Hour, int Minute)[] DailyTemplateSlots =
        {
            ("SG-PT-01", 0, 0),
            ("DN-NT-01", 5, 0),
            ("HN-HL-01", 5, 0),
            ("SG-VT-01", 5, 0),
            ("CT-RG-01", 5, 30),
            ("HN-DN-01", 5, 30),
            ("HN-HP-01", 5, 30),
            ("SG-NT-01", 5, 30),
            ("HN-TH-01", 6, 0),
            ("HN-HP-01", 7, 0),
            ("HN-NB-01", 7, 0),
            ("NT-DL-01", 7, 0),
            ("SG-PT-01", 7, 0),
            ("SG-DL-01", 7, 0),
            ("SG-RG-01", 7, 0),
            ("DN-HUE-01", 8, 0),
            ("HN-HL-01", 8, 0),
            ("SG-CT-01", 8, 0),
            ("SG-VT-01", 8, 0),
            ("DN-NT-01", 8, 30),
            ("HN-HP-01", 8, 30),
            ("CT-RG-01", 9, 0),
            ("HN-DN-01", 9, 0),
            ("HN-HL-01", 10, 0),
            ("HN-HP-01", 10, 0),
            ("HN-NB-01", 10, 0),
            ("HN-HP-01", 11, 30),
            ("CT-RG-01", 13, 0),
            ("HN-HL-01", 13, 0),
            ("HN-NB-01", 13, 0),
            ("HN-TH-01", 13, 0),
            ("NT-DL-01", 13, 0),
            ("SG-CT-01", 13, 0),
            ("SG-PT-01", 13, 0),
            ("SG-VT-01", 13, 0),
            ("DN-HUE-01", 13, 30),
            ("HN-HL-01", 14, 0),
            ("HN-HP-01", 14, 0),
            ("HN-HP-01", 14, 30),
            ("SG-DL-01", 14, 30),
            ("SG-RG-01", 15, 0),
            ("DN-NT-01", 16, 30),
            ("HN-NB-01", 16, 30),
            ("DN-HUE-01", 17, 0),
            ("HN-HP-01", 17, 0),
            ("CT-RG-01", 17, 30),
            ("HN-HL-01", 17, 30),
            ("HN-TH-01", 17, 30),
            ("SG-VT-01", 17, 30),
            ("HN-HL-01", 18, 0),
            ("HN-HP-01", 18, 0),
            ("NT-DL-01", 18, 0),
            ("SG-CT-01", 18, 15),
            ("SG-PT-01", 19, 0),
            ("HN-NB-01", 19, 30),
            ("DN-NT-01", 20, 0),
            ("HN-DN-01", 20, 0),
            ("HN-SG-01", 20, 0),
            ("SG-NT-01", 20, 0),
            ("CT-RG-01", 20, 30),
            ("DN-HUE-01", 21, 0),
            ("HN-HP-01", 21, 0),
            ("HN-HL-01", 21, 30),
            ("HN-TH-01", 22, 0),
            ("SG-DL-01", 22, 0),
            ("HN-HP-01", 22, 30),
            ("CT-RG-01", 23, 30)
        };

        /// <summary>
        /// Mỗi lần mở app: xem 14 ngày tới, ngày/tuyến/khung giờ nào chưa có lịch trình
        /// (chưa seed hoặc người dùng chưa tạo) thì tạo chuyến theo mẫu DailyTemplateSlots,
        /// chọn xe rảnh của tuyến và tài xế rảnh (có thời gian quay đầu 60 phút, không
        /// chồng giờ). Không đụng tới lịch người dùng đã tạo và chạy lại nhiều lần vẫn không trùng.
        /// </summary>
        private static void SeedDailyTemplateSchedules(AppDbContext db)
        {
            const int turnaroundMinutes = 60;
            const string createdBy = "DailyTemplate";

            var today = DateTime.Today;
            var routes = db.Routes.Where(r => r.Status == "Active").ToDictionary(r => r.RouteCode);
            var vehiclesByRoute = db.Vehicles
                .Where(v => v.RouteId != null && v.Status != "Maintenance")
                .OrderBy(v => v.Id)
                .ToList()
                .GroupBy(v => v.RouteId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());
            var drivers = db.Drivers.Where(d => d.Status == "Active").OrderBy(d => d.DriverCode).ToList();
            if (drivers.Count == 0 || vehiclesByRoute.Count == 0) return;

            // Chỉ nạp lịch từ 2 ngày trước (tuyến dài nhất 32 giờ vẫn có thể còn đang chạy)
            var loadedSchedules = db.Schedules
                .Where(s => s.DepartureTime >= today.AddDays(-2))
                .ToList();
            var vehicleBusy = loadedSchedules
                .Select(s => (Id: s.VehicleId, Start: s.DepartureTime, End: s.EstimatedArrivalTime))
                .ToList();
            var driverBusy = (
                    from a in db.DriverAssignments
                    join s in db.Schedules on a.ScheduleId equals s.Id
                    select new { a.DriverId, s.DepartureTime, s.EstimatedArrivalTime })
                .AsEnumerable()
                .Select(x => (Id: x.DriverId, Start: x.DepartureTime, End: x.EstimatedArrivalTime))
                .ToList();
            var coveredSlots = loadedSchedules
                .Select(s => (s.RouteId, s.DepartureTime.Date, s.DepartureTime.Hour, s.DepartureTime.Minute))
                .ToHashSet();
            // Chỉ số UNIQUE trên ScheduleCode không lọc IsDeleted -> phải né cả bản ghi đã xóa mềm
            var usedCodes = db.Schedules.IgnoreQueryFilters()
                .Where(s => s.ScheduleCode.StartsWith("TPL-"))
                .Select(s => s.ScheduleCode)
                .ToHashSet();

            bool IsBusy(List<(int Id, DateTime Start, DateTime End)> windows, int id, DateTime departure, DateTime arrival) =>
                windows.Any(w => w.Id == id &&
                                 w.Start < arrival.AddMinutes(turnaroundMinutes) &&
                                 departure.AddMinutes(-turnaroundMinutes) < w.End);

            int nextDriverIndex = 0;
            Driver? PickFreeDriver(DateTime departure, DateTime arrival, IEnumerable<int> excluded)
            {
                for (int offset = 0; offset < drivers.Count; offset++)
                {
                    int index = (nextDriverIndex + offset) % drivers.Count;
                    var driver = drivers[index];
                    if (excluded.Contains(driver.Id)) continue;
                    if (IsBusy(driverBusy, driver.Id, departure, arrival)) continue;
                    nextDriverIndex = (index + 1) % drivers.Count;
                    return driver;
                }
                return null;
            }

            var created = new List<Schedule>();

            for (int dayOffset = 1; dayOffset <= DailyTemplateHorizonDays; dayOffset++)
            {
                var day = today.AddDays(dayOffset);

                foreach (var slot in DailyTemplateSlots)
                {
                    if (!routes.TryGetValue(slot.RouteCode, out var route)) continue;
                    if (!vehiclesByRoute.TryGetValue(route.Id, out var routeVehicles)) continue;
                    if (coveredSlots.Contains((route.Id, day, slot.Hour, slot.Minute))) continue;

                    var code = $"TPL-{day:yyyyMMdd}-{route.RouteCode}-{slot.Hour:00}{slot.Minute:00}";
                    if (usedCodes.Contains(code)) continue;

                    var departure = day.AddHours(slot.Hour).AddMinutes(slot.Minute);
                    var arrival = departure.AddHours((double)route.EstimatedHours);

                    var vehicle = routeVehicles.FirstOrDefault(v => !IsBusy(vehicleBusy, v.Id, departure, arrival));
                    if (vehicle == null) continue;

                    // Lái phụ chỉ gán cho tuyến dài (>= 6 giờ) hoặc chuyến đêm (>= 20h).
                    // Thiếu tài xế thì bỏ trống khung giờ này (lần mở app sau bơm bù) còn hơn tạo chuyến không lái.
                    var roles = route.EstimatedHours >= 6m || departure.Hour >= 20
                        ? new[] { "Primary", "Secondary" }
                        : new[] { "Primary" };
                    var pickedDrivers = new List<Driver>();
                    foreach (var role in roles)
                    {
                        var driver = PickFreeDriver(departure, arrival, pickedDrivers.Select(d => d.Id));
                        if (driver == null) break;
                        pickedDrivers.Add(driver);
                    }
                    if (pickedDrivers.Count < roles.Length) continue;
                    foreach (var d in pickedDrivers)
                        driverBusy.Add((d.Id, departure, arrival));

                    var schedule = new Schedule
                    {
                        ScheduleCode = code,
                        RouteId = route.Id,
                        VehicleId = vehicle.Id,
                        DepartureTime = departure,
                        EstimatedArrivalTime = arrival,
                        Status = "Scheduled",
                        Notes = "Lịch chạy cố định hằng ngày",
                        CreatedBy = createdBy
                    };
                    for (int i = 0; i < roles.Length; i++)
                    {
                        schedule.DriverAssignments.Add(new DriverAssignment
                        {
                            DriverId = pickedDrivers[i].Id,
                            Role = roles[i],
                            AssignmentStatus = "Assigned",
                            CreatedBy = createdBy
                        });
                    }

                    vehicleBusy.Add((vehicle.Id, departure, arrival));
                    coveredSlots.Add((route.Id, day, slot.Hour, slot.Minute));
                    usedCodes.Add(code);
                    created.Add(schedule);
                }
            }

            if (created.Count > 0)
            {
                db.Schedules.AddRange(created);
                db.SaveChanges();
            }
        }

        private static void SeedOrUpdateStationCoordinatesAndRoutes(AppDbContext db)
        {
            var stationData = new[]
            {
                new { Code = "BX-MYDINH", Name = "Bến xe Mỹ Đình", Addr = "Số 20 Phạm Hùng, Nam Từ Liêm", City = "Hà Nội", Lat = 21.028511, Lng = 105.778330 },
                new { Code = "BX-GIAPBAT", Name = "Bến xe Giáp Bát", Addr = "Km6 Giải Phóng, Hoàng Mai", City = "Hà Nội", Lat = 20.979882, Lng = 105.843702 },
                new { Code = "BX-HAIHAI", Name = "Trạm dừng Hải Dương (Cao tốc 5B)", Addr = "Gia Lộc, Hải Dương", City = "Hải Dương", Lat = 20.884500, Lng = 106.321400 },
                new { Code = "BX-NIEMNGHIA", Name = "Bến xe Niệm Nghĩa", Addr = "Trần Nguyên Hãn, Lê Chân", City = "Hải Phòng", Lat = 20.849310, Lng = 106.671510 },
                new { Code = "BX-VINH", Name = "Bến xe Trung tâm TP. Vinh", Addr = "Số 77 Lê Lợi, TP. Vinh", City = "Nghệ An", Lat = 18.679585, Lng = 105.681335 },
                new { Code = "BX-HUE", Name = "Bến xe Phía Nam Huế", Addr = "97 An Dương Vương, TP. Huế", City = "Thừa Thiên Huế", Lat = 16.443512, Lng = 107.599182 },
                new { Code = "BX-DANANG", Name = "Bến xe Trung tâm Đà Nẵng", Addr = "Tôn Đức Thắng, Liên Chiểu", City = "Đà Nẵng", Lat = 16.059424, Lng = 108.172459 },
                new { Code = "BX-NHATRANG", Name = "Bến xe Phía Nam Nha Trang", Addr = "Km 6 đường 23/10, Vĩnh Trung", City = "Khánh Hòa", Lat = 12.241520, Lng = 109.155820 },
                new { Code = "BX-DALAT", Name = "Bến xe Liên tỉnh Đà Lạt", Addr = "Số 1 Tô Hiến Thành, P.3", City = "Lâm Đồng", Lat = 11.925528, Lng = 108.444747 },
                new { Code = "BX-DAUGIAY", Name = "Trạm dừng nghỉ Dầu Giây", Addr = "Ngã 3 Dầu Giây, Thống Nhất", City = "Đồng Nai", Lat = 10.931215, Lng = 107.126430 },
                new { Code = "BX-MIENDONG", Name = "Bến xe Miền Đông mới", Addr = "501 Hoàng Hữu Nam, TP. Thủ Đức", City = "TP. Hồ Chí Minh", Lat = 10.875630, Lng = 106.815520 },
                new { Code = "BX-VUNGTAU", Name = "Bến xe TP. Vũng Tàu", Addr = "192 Nam Kỳ Khởi Nghĩa, Thắng Tam", City = "Bà Rịa - Vũng Tàu", Lat = 10.355600, Lng = 107.084300 }
            };

            var existingStations = db.Stations.ToDictionary(s => s.StationCode);
            bool hasChanges = false;

            foreach (var item in stationData)
            {
                if (existingStations.TryGetValue(item.Code, out var station))
                {
                    if (station.Latitude == null || station.Longitude == null)
                    {
                        station.Latitude = item.Lat;
                        station.Longitude = item.Lng;
                        hasChanges = true;
                    }
                }
                else
                {
                    var newStation = new Station
                    {
                        StationCode = item.Code,
                        StationName = item.Name,
                        Address = item.Addr,
                        City = item.City,
                        Status = "Active",
                        Latitude = item.Lat,
                        Longitude = item.Lng,
                        CreatedBy = "System"
                    };
                    db.Stations.Add(newStation);
                    existingStations[item.Code] = newStation;
                    hasChanges = true;
                }
            }

            if (hasChanges)
            {
                db.SaveChanges();
            }

            // Gán trạm dừng cho các tuyến xe nếu tuyến xe chưa có trạm
            var routes = db.Routes.Include(r => r.Stations).ToList();
            var routeStationMap = new Dictionary<string, string[]>
            {
                ["HN-DN-01"] = new[] { "BX-MYDINH", "BX-GIAPBAT", "BX-VINH", "BX-HUE", "BX-DANANG" },
                ["HN-SG-01"] = new[] { "BX-MYDINH", "BX-GIAPBAT", "BX-VINH", "BX-DANANG", "BX-NHATRANG", "BX-MIENDONG" },
                ["SG-DL-01"] = new[] { "BX-MIENDONG", "BX-DAUGIAY", "BX-DALAT" },
                ["HN-HP-01"] = new[] { "BX-MYDINH", "BX-GIAPBAT", "BX-HAIHAI", "BX-NIEMNGHIA" },
                ["SG-VT-01"] = new[] { "BX-MIENDONG", "BX-DAUGIAY", "BX-VUNGTAU" }
            };

            bool routeChanged = false;
            foreach (var route in routes)
            {
                if (routeStationMap.TryGetValue(route.RouteCode, out var stationCodes))
                {
                    if (route.Stations.Count == 0)
                    {
                        foreach (var code in stationCodes)
                        {
                            if (existingStations.TryGetValue(code, out var st))
                            {
                                route.Stations.Add(st);
                                routeChanged = true;
                            }
                        }
                    }
                }
            }

            if (routeChanged)
            {
                db.SaveChanges();
            }
        }
    }
}
