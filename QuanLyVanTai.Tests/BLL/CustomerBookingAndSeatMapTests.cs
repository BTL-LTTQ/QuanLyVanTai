using System.Drawing;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class CustomerBookingAndSeatMapTests
    {
        [Theory]
        [InlineData("Giường nằm 22 chỗ + WC", 22, VehicleLayoutType.Sleeper22WC)]
        [InlineData("Giường nằm 24 chỗ", 24, VehicleLayoutType.Sleeper24)]
        [InlineData("Giường nằm 32 chỗ + WC", 32, VehicleLayoutType.Sleeper32WC)]
        [InlineData("Giường nằm 34 chỗ", 34, VehicleLayoutType.Sleeper34)]
        public void DetermineLayoutType_ReturnsCorrectLayoutType(string vehicleType, int totalSeats, VehicleLayoutType expected)
        {
            var actual = SeatMapService.DetermineLayoutType(vehicleType, totalSeats);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void DetermineLayoutType_LegacyTypeName_FallsBackToSeatCount()
        {
            Assert.Equal(VehicleLayoutType.Sleeper34, SeatMapService.DetermineLayoutType("Giường nằm", 34));
        }

        [Fact]
        public void VehicleTypeCatalog_EveryTypeLayoutMatchesSeatCount()
        {
            Assert.Equal(VehicleTypeCatalog.All.Count, VehicleTypeCatalog.All.Select(t => t.Name).Distinct().Count());

            foreach (var info in VehicleTypeCatalog.All)
            {
                Assert.Equal(info.LayoutType, SeatMapService.DetermineLayoutType(info.Name, info.TotalSeats));
                Assert.True(SeatMapService.IsSleeperLayout(info.LayoutType));

                var seats = SeatMapService.GenerateSeatTemplate(info.LayoutType, info.TotalSeats, 200000);
                Assert.Equal(info.TotalSeats, seats.Count);
                Assert.Equal(seats.Count, seats.Select(s => s.SeatCode).Distinct().Count());

                var facilities = SeatMapService.GenerateFacilityTemplate(info.LayoutType);
                Assert.All(facilities, f =>
                    Assert.DoesNotContain(seats, s => s.Floor == f.Floor && s.Row == f.Row && s.Column == f.Column));
            }
        }

        [Theory]
        [InlineData("Giường nằm 22 chỗ + WC", 22)]
        [InlineData("Giường nằm 24 chỗ", 24)]
        [InlineData("Giường nằm 32 chỗ + WC", 32)]
        [InlineData("Giường nằm 34 chỗ", 34)]
        public void SeededVehicleTypes_AreSupportedWithMatchingSeatCount(string vehicleType, int totalSeats)
        {
            var info = VehicleTypeCatalog.FindByName(vehicleType);
            Assert.NotNull(info);
            Assert.Equal(totalSeats, info!.TotalSeats);
        }

        [Fact]
        public void GenerateSeatTemplate_Sleeper22WC_GeneratesTwoFloorsAndWc()
        {
            var seats = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper22WC, 22, 300000);
            Assert.Equal(22, seats.Count);

            var floor1 = seats.Where(s => s.Floor == 1).ToList();
            var floor2 = seats.Where(s => s.Floor == 2).ToList();
            Assert.Equal(11, floor1.Count);
            Assert.Equal(11, floor2.Count);
            Assert.All(floor1, s => Assert.StartsWith("A", s.SeatCode));
            Assert.All(floor2, s => Assert.StartsWith("B", s.SeatCode));
            Assert.Contains(seats, s => s.SeatCode == "A01");
            Assert.Contains(seats, s => s.SeatCode == "B11");

            var facility = Assert.Single(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper22WC));
            Assert.Equal("WC", facility.Label);
            Assert.Equal(1, facility.Floor);
        }

        [Fact]
        public void GenerateSeatTemplate_Sleeper32WC_GeneratesTwoFloorsAndWc()
        {
            var seats = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper32WC, 32, 350000);
            Assert.Equal(32, seats.Count);

            var floor1 = seats.Where(s => s.Floor == 1).ToList();
            var floor2 = seats.Where(s => s.Floor == 2).ToList();
            Assert.Equal(16, floor1.Count);
            Assert.Equal(16, floor2.Count);
            Assert.All(floor1, s => Assert.StartsWith("A", s.SeatCode));
            Assert.All(floor2, s => Assert.StartsWith("B", s.SeatCode));
            Assert.Contains(seats, s => s.SeatCode == "A01");
            Assert.Contains(seats, s => s.SeatCode == "B16");

            var facility = Assert.Single(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper32WC));
            Assert.Equal("WC", facility.Label);
            Assert.Equal(1, facility.Floor);
        }

        [Fact]
        public void GenerateSeatTemplate_Sleeper34_GeneratesTwoFloorsAAndB()
        {
            var seats = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper34, 34, 350000);
            Assert.Equal(34, seats.Count);

            var floor1 = seats.Where(s => s.Floor == 1).ToList();
            var floor2 = seats.Where(s => s.Floor == 2).ToList();

            Assert.Equal(17, floor1.Count);
            Assert.Equal(17, floor2.Count);

            Assert.All(floor1, s => Assert.StartsWith("A", s.SeatCode));
            Assert.All(floor2, s => Assert.StartsWith("B", s.SeatCode));
            Assert.Empty(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper34));
        }

        [Fact]
        public void GenerateSeatTemplate_Sleeper24_GeneratesTwoFloorsAndCabins()
        {
            var seats = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper24, 24, 450000);
            Assert.Equal(24, seats.Count);

            var floor1 = seats.Where(s => s.Floor == 1).ToList();
            var floor2 = seats.Where(s => s.Floor == 2).ToList();

            Assert.Equal(12, floor1.Count);
            Assert.Equal(12, floor2.Count);

            Assert.All(seats, s => Assert.StartsWith("P", s.SeatCode));
            Assert.Contains(seats, s => s.SeatCode == "P01");
            Assert.Contains(seats, s => s.SeatCode == "P24");
        }

        [Theory]
        [InlineData("TET2026", 1000000, true, 200000, 800000)]
        [InlineData("TET2026", 2000000, true, 300000, 1700000)]
        [InlineData("VIP10", 500000, true, 50000, 450000)]
        [InlineData("GIAM50K", 300000, true, 50000, 250000)]
        [InlineData("GIAM50K", 100000, false, 0, 100000)]
        [InlineData("CHAOBANMOI", 200000, true, 30000, 170000)]
        [InlineData("INVALID_CODE", 500000, false, 0, 500000)]
        [InlineData("", 500000, false, 0, 500000)]
        public async Task VerifyPromotionAsync_CalculatesCorrectDiscount(
            string code, decimal subTotal, bool expectedValid, decimal expectedDiscount, decimal expectedFinal)
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedPromotionsAsync(db);

            var service = new CustomerBookingService(db);
            var result = await service.VerifyPromotionAsync(code, subTotal);

            Assert.Equal(expectedValid, result.IsValid);
            Assert.Equal(expectedDiscount, result.DiscountAmount);
            Assert.Equal(expectedFinal, result.FinalTotal);
        }

        [Theory]
        [InlineData("Đang áp dụng", -1, false)] // Hết hạn: EndDate = hôm qua
        [InlineData("Đã kết thúc", 30, false)]  // Còn hạn nhưng trạng thái đã kết thúc
        [InlineData("Đang áp dụng", 30, true)]  // Còn hạn và đang áp dụng
        public async Task VerifyPromotionAsync_ChecksStatusAndExpiry(string status, int endDateOffsetDays, bool expectedValid)
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            db.Promotions.Add(new QuanLyVanTai.DAL.Models.Promotion
            {
                Code = "CHECKDATE", Name = "Kiểm tra hạn sử dụng", DiscountType = "Giảm giá %",
                DiscountValue = "10%", StartDate = DateTime.Today.AddDays(-30),
                EndDate = DateTime.Today.AddDays(endDateOffsetDays), Status = status
            });
            await db.SaveChangesAsync();

            var service = new CustomerBookingService(db);
            var result = await service.VerifyPromotionAsync("CHECKDATE", 500000);

            Assert.Equal(expectedValid, result.IsValid);
            Assert.Equal(expectedValid ? 50000m : 0m, result.DiscountAmount);
        }

        [Fact]
        public void GenerateQrCode_ReturnsValidBitmap()
        {
            string sampleData = "K7M9P2";
            using var bitmap = TicketPdfExportService.GenerateQrCode(sampleData, 3);

            Assert.NotNull(bitmap);
            Assert.True(bitmap.Width > 50);
            Assert.True(bitmap.Height > 50);
        }

        [Fact]
        public void DrawTicket_RendersWithoutException()
        {
            var ticket = new TicketReceiptDto
            {
                TicketCode = "TK20261010001",
                CustomerName = "Nguyễn Văn Test",
                CustomerPhone = "0912345678",
                RouteName = "Hà Nội - Đà Nẵng",
                RouteCode = "HN-DN-01",
                LicensePlate = "29B-123.45",
                VehicleType = "Giường nằm 34 chỗ",
                SeatNumber = "A01",
                Floor = 1,
                DepartureTime = DateTime.Now.AddDays(1),
                OriginalPrice = 350000,
                FinalPrice = 350000,
                PaymentStatus = "Paid",
                QrCodeContent = "QLVT|TEST"
            };

            using var bmp = new Bitmap(800, 600);
            using var g = Graphics.FromImage(bmp);

            var ex = Record.Exception(() =>
            {
                TicketPdfExportService.DrawTicket(g, ticket, new Rectangle(0, 0, bmp.Width, bmp.Height));
            });

            Assert.Null(ex);
        }

        [Fact]
        public async Task RegisterAsync_CreatesAccountWithCustomerRole()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            var authService = new AuthService(db);

            var req = new RegisterRequestDto
            {
                Username = "khachhang_test_" + Guid.NewGuid().ToString("N")[..8],
                Password = "Password123@",
                ConfirmPassword = "Password123@",
                FullName = "Nguyễn Khách Hàng",
                Email = "khachhang" + Guid.NewGuid().ToString("N")[..6] + "@test.com",
                PhoneNumber = "0912345678"
            };
            var otpRes = await authService.RequestRegistrationOtpAsync(req.Email!);
            Assert.True(otpRes.Success);
            req.Otp = otpRes.GeneratedOtp;

            var result = await authService.RegisterAsync(req);

            Assert.True(result.Success);
            var account = await db.Accounts.FindAsync(result.CreatedAccountId);
            Assert.NotNull(account);
            Assert.Equal(Core.Security.SystemRoles.Customer, account.Role);
            Assert.Equal("Khách hàng", account.Role);
        }

        [Fact]
        public async Task BookTicketsAsync_ValidationFails_WhenInputsInvalid()
        {
            var service = new CustomerBookingService();

            var res1 = await service.BookTicketsAsync(new BookingRequestDto { CustomerName = "" });
            Assert.False(res1.Success);
            Assert.Contains("Họ và tên", res1.Message);

            var res2 = await service.BookTicketsAsync(new BookingRequestDto { CustomerName = "Nguyễn Văn A", CustomerPhone = "" });
            Assert.False(res2.Success);
            Assert.Contains("Số điện thoại", res2.Message);

            var res3 = await service.BookTicketsAsync(new BookingRequestDto { CustomerName = "Nguyễn Văn A", CustomerPhone = "0987654321", SelectedSeats = new List<string>() });
            Assert.False(res3.Success);
            Assert.Contains("chọn ít nhất 1 chỗ", res3.Message);
        }

        [Fact]
        public async Task BookTicketsAsync_Success_AndDetectsSeatConflict()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedBasicAsync(db);
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedPromotionsAsync(db);

            var service = new CustomerBookingService(db);
            var departureTime = DateTime.UtcNow.Date.AddDays(2).AddHours(8);

            var request = new BookingRequestDto
            {
                CustomerName = "Trần Thị Lan",
                CustomerPhone = "0905123456",
                VehicleId = 1,
                RouteId = 1,
                DepartureTime = departureTime,
                SelectedSeats = new List<string> { "A01", "A02" },
                PromotionCode = "VIP10",
                AccountId = 1
            };

            // Lần 1: Đặt thành công
            var result = await service.BookTicketsAsync(request);
            Assert.True(result.Success);
            Assert.Equal(2, result.CreatedTicketIds.Count);
            Assert.Equal(2, result.CreatedTicketCodes.Count);

            // Kiểm tra tính toán giá: 350.000 * 2 = 700.000; VIP10 (-10%) = 70.000 -> 630.000
            Assert.Equal(700000m, result.TotalAmount);
            Assert.Equal(70000m, result.DiscountAmount);
            Assert.Equal(630000m, result.FinalAmount);

            // Lần 2: Người khác cố đặt trùng ghế "A01" trên cùng chuyến -> phát hiện tranh chấp
            var conflictRequest = new BookingRequestDto
            {
                CustomerName = "Lê Văn B",
                CustomerPhone = "0912999888",
                VehicleId = 1,
                RouteId = 1,
                DepartureTime = departureTime,
                SelectedSeats = new List<string> { "A01", "A03" }
            };
            var conflictResult = await service.BookTicketsAsync(conflictRequest);
            Assert.False(conflictResult.Success);
            Assert.Contains("A01", conflictResult.Message);

            // Kiểm tra GetTicketReceiptsAsync
            var receipts = await service.GetTicketReceiptsAsync(result.CreatedTicketIds);
            Assert.Equal(2, receipts.Count);
            Assert.Contains(receipts, r => r.SeatNumber == "A01");
            Assert.All(receipts, r =>
            {
                Assert.Equal("Trần Thị Lan", r.CustomerName);
                Assert.NotNull(r.TicketCode);
                Assert.Equal(6, r.TicketCode.Length);
                Assert.Matches("^[A-Z0-9]{6}$", r.TicketCode);
                Assert.Equal(r.TicketCode, r.QrCodeContent);
            });
        }

        [Fact]
        public async Task TicketCreation_GeneratesUniqueRandom6CharCodesAcrossBothFlows()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedBasicAsync(db);
            var departure = DateTime.Today.AddDays(2).AddHours(8);

            var booking = await new CustomerBookingService(db).BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách kiểm thử", CustomerPhone = "0905123456",
                RouteId = 1, VehicleId = 1, DepartureTime = departure,
                SelectedSeats = ["A01", "A02", "A03", "A04"]
            });
            Assert.True(booking.Success, booking.Message);
            Assert.Equal(4, booking.CreatedTicketCodes.Count);

            var manual = await new TicketService(db).CreateTicketAsync(new QuanLyVanTai.DAL.Models.Ticket
            {
                CustomerName = "Khách tại quầy", CustomerPhone = "0905123456", Price = 350000m,
                RouteId = 1, VehicleId = 1, SeatNumber = "A05", DepartureTime = departure
            });
            Assert.True(manual.Success, manual.Message);

            var allCodes = booking.CreatedTicketCodes.Append(manual.Ticket!.TicketCode).ToList();
            Assert.Equal(5, allCodes.Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.All(allCodes, code =>
            {
                Assert.Equal(6, code.Length);
                Assert.Matches("^[ABCDEFGHJKLMNPQRSTUVWXYZ23456789]{6}$", code);
            });
        }

        [Fact]
        public void GenerateSeatTemplate_All4Layouts_MatchExactFloorCodesPricesAndWcCoordinates()
        {
            const decimal basePrice = 200000m;

            // Sleeper22WC: A01-A11 (x1.0), B01-B11 (x0.95), WC floor 1 row 6 col 4
            var s22 = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper22WC, 22, basePrice);
            Assert.Equal(22, s22.Count);
            Assert.Equal(Enumerable.Range(1, 11).Select(i => $"A{i:D2}"), s22.Where(s => s.Floor == 1).Select(s => s.SeatCode));
            Assert.Equal(Enumerable.Range(1, 11).Select(i => $"B{i:D2}"), s22.Where(s => s.Floor == 2).Select(s => s.SeatCode));
            Assert.All(s22.Where(s => s.Floor == 1), s => Assert.Equal(basePrice, s.FinalPrice));
            Assert.All(s22.Where(s => s.Floor == 2), s => Assert.Equal(basePrice * 0.95m, s.FinalPrice));
            var wc22 = Assert.Single(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper22WC));
            Assert.Equal((1, 6, 4, "WC"), (wc22.Floor, wc22.Row, wc22.Column, wc22.Label));

            // Sleeper24: P01-P12 (x1.3 VIP), P13-P24 (x1.25 VIP)
            var s24 = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper24, 24, basePrice);
            Assert.Equal(24, s24.Count);
            Assert.Equal(Enumerable.Range(1, 12).Select(i => $"P{i:D2}"), s24.Where(s => s.Floor == 1).Select(s => s.SeatCode));
            Assert.Equal(Enumerable.Range(13, 12).Select(i => $"P{i:D2}"), s24.Where(s => s.Floor == 2).Select(s => s.SeatCode));
            Assert.All(s24.Where(s => s.Floor == 1), s => Assert.Equal(basePrice * 1.3m, s.FinalPrice));
            Assert.All(s24.Where(s => s.Floor == 2), s => Assert.Equal(basePrice * 1.25m, s.FinalPrice));
            Assert.Empty(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper24));

            // Sleeper32WC: A01-A16 (x1.0), B01-B16 (x0.95), WC floor 1 row 6 col 3
            var s32 = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper32WC, 32, basePrice);
            Assert.Equal(32, s32.Count);
            Assert.Equal(Enumerable.Range(1, 16).Select(i => $"A{i:D2}"), s32.Where(s => s.Floor == 1).Select(s => s.SeatCode));
            Assert.Equal(Enumerable.Range(1, 16).Select(i => $"B{i:D2}"), s32.Where(s => s.Floor == 2).Select(s => s.SeatCode));
            Assert.All(s32.Where(s => s.Floor == 1), s => Assert.Equal(basePrice, s.FinalPrice));
            Assert.All(s32.Where(s => s.Floor == 2), s => Assert.Equal(basePrice * 0.95m, s.FinalPrice));
            var wc32 = Assert.Single(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper32WC));
            Assert.Equal((1, 6, 3, "WC"), (wc32.Floor, wc32.Row, wc32.Column, wc32.Label));

            // Sleeper34: A01-A17 (x1.0), B01-B17 (x0.95)
            var s34 = SeatMapService.GenerateSeatTemplate(VehicleLayoutType.Sleeper34, 34, basePrice);
            Assert.Equal(34, s34.Count);
            Assert.Equal(Enumerable.Range(1, 17).Select(i => $"A{i:D2}"), s34.Where(s => s.Floor == 1).Select(s => s.SeatCode));
            Assert.Equal(Enumerable.Range(1, 17).Select(i => $"B{i:D2}"), s34.Where(s => s.Floor == 2).Select(s => s.SeatCode));
            Assert.All(s34.Where(s => s.Floor == 1), s => Assert.Equal(basePrice, s.FinalPrice));
            Assert.All(s34.Where(s => s.Floor == 2), s => Assert.Equal(basePrice * 0.95m, s.FinalPrice));
            Assert.Empty(SeatMapService.GenerateFacilityTemplate(VehicleLayoutType.Sleeper34));
        }

        [Fact]
        public async Task GetVehicleSeatMapAsync_MapsPaidToBooked_PendingToHolding_CancelledToAvailable_AndMatchesByHour()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedBasicAsync(db);
            var dep = new DateTime(2026, 12, 30, 10, 0, 0);

            db.Tickets.AddRange(
                new QuanLyVanTai.DAL.Models.Ticket { TicketCode = "SM_PD1", CustomerName = "Paid", CustomerPhone = "0901111111", RouteId = 1, VehicleId = 1, SeatNumber = "a01", Price = 350000, PaymentStatus = "Paid", TicketStatus = "Booked", DepartureTime = dep.AddMinutes(15) },
                new QuanLyVanTai.DAL.Models.Ticket { TicketCode = "SM_HD1", CustomerName = "Pending", CustomerPhone = "0901111112", RouteId = 1, VehicleId = 1, SeatNumber = "A02", Price = 350000, PaymentStatus = "Pending", TicketStatus = "Booked", DepartureTime = dep.AddMinutes(45) },
                new QuanLyVanTai.DAL.Models.Ticket { TicketCode = "SM_CN1", CustomerName = "Cancelled", CustomerPhone = "0901111113", RouteId = 1, VehicleId = 1, SeatNumber = "A03", Price = 350000, PaymentStatus = "Refunded", TicketStatus = "Cancelled", DepartureTime = dep },
                new QuanLyVanTai.DAL.Models.Ticket { TicketCode = "SM_OH1", CustomerName = "OtherHour", CustomerPhone = "0901111114", RouteId = 1, VehicleId = 1, SeatNumber = "A04", Price = 350000, PaymentStatus = "Paid", TicketStatus = "Booked", DepartureTime = dep.AddHours(1) }
            );
            await db.SaveChangesAsync();

            var seatMapService = new SeatMapService(db);
            var map = await seatMapService.GetVehicleSeatMapAsync(1, dep);

            Assert.Equal(SeatState.Booked, map.Seats.Single(s => s.SeatCode == "A01").State);
            Assert.Equal(SeatState.Holding, map.Seats.Single(s => s.SeatCode == "A02").State);
            Assert.Equal(SeatState.Available, map.Seats.Single(s => s.SeatCode == "A03").State);
            Assert.Equal(SeatState.Available, map.Seats.Single(s => s.SeatCode == "A04").State);
            Assert.Equal(350000m, map.BasePrice);
        }

        [Fact]
        public async Task GetVehicleSeatMapAsync_HandlesUnassignedRoute_MismatchedSeats_AndEmptyTrip()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedBasicAsync(db);
            // Xe id=2 chưa gán tuyến (RouteId = null), 24 chỗ
            db.Vehicles.Add(new QuanLyVanTai.DAL.Models.Vehicle
            {
                Id = 99, LicensePlate = "29B-MISMATCH", VehicleType = "Giường nằm 34 chỗ",
                TotalSeats = 22, Status = "Ready", RouteId = null
            });
            await db.SaveChangesAsync();

            var seatMapService = new SeatMapService(db);
            var dep = new DateTime(2026, 12, 31, 8, 0, 0);

            var freeMap = await seatMapService.GetVehicleSeatMapAsync(2, dep, basePrice: 280000m);
            Assert.Equal(280000m, freeMap.BasePrice);
            Assert.Equal(24, freeMap.Seats.Count);
            Assert.All(freeMap.Seats, s => Assert.Equal(SeatState.Available, s.State));

            var mismatchMap = await seatMapService.GetVehicleSeatMapAsync(99, dep, basePrice: 260000m);
            Assert.Equal(VehicleLayoutType.Sleeper34, mismatchMap.LayoutType);
            Assert.Equal(34, mismatchMap.Seats.Count);
            Assert.All(mismatchMap.Seats, s => Assert.Equal(SeatState.Available, s.State));
        }

        [Fact]
        public async Task BookTicketsAsync_UsesExactPerSeatPrices_AndRoundsPromoRemainderCorrectly()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedBasicAsync(db);
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedPromotionsAsync(db);
            db.Vehicles.Add(new QuanLyVanTai.DAL.Models.Vehicle
            {
                Id = 50, LicensePlate = "29B-VIP24", VehicleType = "Giường nằm 24 chỗ",
                TotalSeats = 24, Status = "Ready", RouteId = 1
            });
            await db.SaveChangesAsync();

            var bookingService = new CustomerBookingService(db);
            var dep = DateTime.Today.AddDays(3).AddHours(9);

            // Sleeper34: A01 (350,000) + B01 (350,000 * 0.95 = 332,500) = 682,500; VIP10 (-10%) = 68,250 -> 614,250
            var s34Res = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách Đa Tầng",
                CustomerPhone = "0905123456",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep,
                SelectedSeats = ["a01", "b01"],
                PromotionCode = "VIP10"
            });
            Assert.True(s34Res.Success, s34Res.Message);
            Assert.Equal(682500m, s34Res.TotalAmount);
            Assert.Equal(68250m, s34Res.DiscountAmount);
            Assert.Equal(614250m, s34Res.FinalAmount);
            Assert.Equal(s34Res.FinalAmount, db.Tickets.Where(t => s34Res.CreatedTicketIds.Contains(t.Id)).Sum(t => t.Price));

            // Sleeper24 VIP: P01 (350,000 * 1.3 = 455,000) + P13 (350,000 * 1.25 = 437,500) = 892,500
            var vipRes = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách Cabin VIP",
                CustomerPhone = "0905654321",
                RouteId = 1,
                VehicleId = 50,
                DepartureTime = dep,
                SelectedSeats = ["P01", "P13"]
            });
            Assert.True(vipRes.Success, vipRes.Message);
            Assert.Equal(892500m, vipRes.TotalAmount);
            Assert.Equal(0m, vipRes.DiscountAmount);
            Assert.Equal(892500m, vipRes.FinalAmount);
            Assert.Equal(892500m, db.Tickets.Where(t => vipRes.CreatedTicketIds.Contains(t.Id)).Sum(t => t.Price));
        }

        [Fact]
        public async Task BookTicketsAsync_CancellingPendingFreesSeat_AndBlocksDuplicateRequestOrSameHourMinutes()
        {
            using var db = QuanLyVanTai.Tests.Helpers.TestDbContextFactory.Create();
            await QuanLyVanTai.Tests.Helpers.SeedData.SeedBasicAsync(db);
            var bookingService = new CustomerBookingService(db);
            var seatMapService = new SeatMapService(db);
            var dep = DateTime.Today.AddDays(4).AddHours(14);

            // Trùng ghế trong cùng 1 request -> chặn
            var dupReq = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách Trùng",
                CustomerPhone = "0901234567",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep,
                SelectedSeats = ["A05", " a05 "]
            });
            Assert.False(dupReq.Success);

            // Đặt giữ chỗ Pending -> ghế chuyển sang Holding và chặn đặt lệch phút cùng khung giờ
            var pending = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách Giữ Chỗ",
                CustomerPhone = "0901234567",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep.AddMinutes(10),
                SelectedSeats = ["A05"],
                PaymentStatus = "Pending"
            });
            Assert.True(pending.Success);
            Assert.Equal(SeatState.Holding, (await seatMapService.GetVehicleSeatMapAsync(1, dep)).Seats.Single(s => s.SeatCode == "A05").State);

            var secondSameHour = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách Thứ Hai",
                CustomerPhone = "0907654321",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep.AddMinutes(35),
                SelectedSeats = ["A05"],
                PaymentStatus = "Paid"
            });
            Assert.False(secondSameHour.Success);

            // Hủy thanh toán Pending -> ghế giải phóng về Available và đặt lại được
            bool cancelled = await bookingService.CancelPendingTicketsAsync(pending.CreatedTicketIds, "Hủy giao dịch test");
            Assert.True(cancelled);
            Assert.Equal(SeatState.Available, (await seatMapService.GetVehicleSeatMapAsync(1, dep)).Seats.Single(s => s.SeatCode == "A05").State);

            var rebook = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách Đặt Lại",
                CustomerPhone = "0907654321",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep,
                SelectedSeats = ["A05"],
                PaymentStatus = "Paid"
            });
            Assert.True(rebook.Success, rebook.Message);
            Assert.Equal(SeatState.Booked, (await seatMapService.GetVehicleSeatMapAsync(1, dep)).Seats.Single(s => s.SeatCode == "A05").State);
        }
    }
}
