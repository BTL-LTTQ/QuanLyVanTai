using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class PassengerCheckInServiceTests
    {
        [Fact]
        public void ParseTicketCode_WithStandardPayload_ExtractsTicketCode()
        {
            var service = new PassengerCheckInService();
            string qrPayload = "QLVT|MAVE:TK20261017001|TUYEN:HN-DN|GHE:A01|GIA:350000";

            string code = service.ParseTicketCode(qrPayload);

            Assert.Equal("TK20261017001", code);
        }

        [Fact]
        public void ParseTicketCode_WithEqualFormat_ExtractsTicketCode()
        {
            var service = new PassengerCheckInService();
            string qrPayload = "MAVE=TK20261017999;ROUTE=HN-DN";

            string code = service.ParseTicketCode(qrPayload);

            Assert.Equal("TK20261017999", code);
        }

        [Fact]
        public void ParseTicketCode_WithDirectTicketCode_ReturnsUppercaseCode()
        {
            var service = new PassengerCheckInService();
            string code = service.ParseTicketCode("tk20261017005");

            Assert.Equal("TK20261017005", code);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void ParseTicketCode_WithEmptyInput_ReturnsEmptyString(string? input)
        {
            var service = new PassengerCheckInService();
            string code = service.ParseTicketCode(input);

            Assert.Equal(string.Empty, code);
        }

        [Fact]
        public void DecodeQrFromBitmap_WithValidQrImage_ReturnsOriginalText()
        {
            var service = new PassengerCheckInService();
            string originalText = "QLVT|MAVE:TK20261017001|TUYEN:HN-DN|GHE:A01";

            using var bmp = TicketPdfExportService.GenerateQrCode(originalText, 4);
            Assert.NotNull(bmp);

            string? decoded = service.DecodeQrFromBitmap(bmp);

            Assert.Equal(originalText, decoded);
        }

        [Fact]
        public void ParseTicketCode_WithShort6CharCode_ReturnsUppercaseCode()
        {
            var service = new PassengerCheckInService();
            string code = service.ParseTicketCode("k7m9p2");

            Assert.Equal("K7M9P2", code);
        }

        [Fact]
        public void GenerateQrCode_Short6CharCode_ProducesSmallerMatrixThanLegacyPayload()
        {
            using var shortQr = TicketPdfExportService.GenerateQrCode("K7M9P2", 4);
            using var legacyQr = TicketPdfExportService.GenerateQrCode("QLVT|MAVE:TK20261017001|TUYEN:HN-DN|GHE:A01|GIA:350000", 4);

            Assert.True(shortQr.Width < legacyQr.Width, $"Expected compact Version-1 QR ({shortQr.Width}) < legacy ({legacyQr.Width})");
        }

        [Fact]
        public async Task CheckIn_FromCameraFrame_Decodes6CharQrAndRejectsSecondScan()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var fixedNow = new DateTime(2026, 12, 2, 10, 0, 0);
            var ticket = new Ticket
            {
                TicketCode = "K7M9P2",
                CustomerName = "Khách kiểm thử camera",
                CustomerPhone = "0901234567",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "A05",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                DepartureTime = fixedNow.AddHours(2)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => fixedNow);
            using var frame = new Bitmap(640, 480);
            using (var graphics = Graphics.FromImage(frame))
            {
                graphics.Clear(Color.Gray);
                using var qr = TicketPdfExportService.GenerateQrCode("K7M9P2", 6);
                qr.RotateFlip(RotateFlipType.Rotate90FlipNone);
                graphics.DrawImageUnscaled(qr, 160, 80);
            }

            string? payload = service.DecodeQrFromBitmap(frame);
            Assert.Equal("K7M9P2", payload);
            var first = await service.ProcessCheckInAsync(payload!, "CameraStaff");
            var second = await service.ProcessCheckInAsync(payload!, "CameraStaff");

            Assert.True(first.Success);
            Assert.Equal("Boarded", ticket.TicketStatus);
            Assert.Equal("CameraStaff", ticket.UpdatedBy);
            Assert.Equal(CheckInStatus.AlreadyBoarded, second.Status);
        }

        [Fact]
        public void DecodeQrFromBitmap_WithBlankCameraFrame_ReturnsNull()
        {
            using var frame = new Bitmap(640, 480);
            using var graphics = Graphics.FromImage(frame);
            graphics.Clear(Color.White);
            Assert.Null(new PassengerCheckInService().DecodeQrFromBitmap(frame));
        }

        [Fact]
        public void DecodeQrFromBitmap_WithNullBitmap_ReturnsNull()
        {
            var service = new PassengerCheckInService();
            string? decoded = service.DecodeQrFromBitmap(null!);

            Assert.Null(decoded);
        }

        [Fact]
        public void DecodeQrFromFile_WithValidFile_DecodesSuccessfully()
        {
            var service = new PassengerCheckInService();
            string payload = "QLVT|MAVE:TK20261017888|TUYEN:HN-HP|GHE:B05";
            string tempFile = Path.Combine(Path.GetTempPath(), $"qr_test_{Guid.NewGuid():N}.png");

            try
            {
                using (var bmp = TicketPdfExportService.GenerateQrCode(payload, 4))
                {
                    bmp.Save(tempFile, System.Drawing.Imaging.ImageFormat.Png);
                }

                string? decoded = service.DecodeQrFromFile(tempFile);
                Assert.Equal(payload, decoded);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [Fact]
        public void DecodeQrFromFile_WithNonExistentFile_ReturnsNull()
        {
            var service = new PassengerCheckInService();
            string? decoded = service.DecodeQrFromFile("C:\\non_existent_folder_xyz\\qr_missing.png");

            Assert.Null(decoded);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenEmptyCode_ReturnsInvalidQr()
        {
            var service = new PassengerCheckInService();
            var result = await service.ProcessCheckInAsync("");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.InvalidQr, result.Status);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketNotFound_ReturnsNotFoundStatus()
        {
            using var db = TestDbContextFactory.Create();
            var service = new PassengerCheckInService(db);

            var result = await service.ProcessCheckInAsync("TK_NOT_EXIST_999", "StaffTest");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.NotFound, result.Status);
            Assert.Equal("TK_NOT_EXIST_999", result.TicketCode);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketCancelled_ReturnsCancelledStatus()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK20261017001",
                CustomerName = "Nguyễn Văn Hủy",
                CustomerPhone = "0912345678",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "A01",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Cancelled",
                DepartureTime = DateTime.UtcNow.AddDays(1)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db);
            var result = await service.ProcessCheckInAsync("QLVT|MAVE:TK20261017001", "Lơ xe");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.Cancelled, result.Status);
            Assert.Contains("ĐÃ BỊ HỦY", result.Message);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketUnpaid_ReturnsUnpaidStatus()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK20261017002",
                CustomerName = "Lê Thị Chưa Trả Tiền",
                CustomerPhone = "0987654321",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "A02",
                Price = 350000,
                PaymentStatus = "Pending",
                TicketStatus = "Booked",
                DepartureTime = DateTime.UtcNow.AddDays(1)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db);
            var result = await service.ProcessCheckInAsync("TK20261017002", "Lơ xe");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.Unpaid, result.Status);
            Assert.Contains("CHƯA THANH TOÁN", result.Message);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenValidTicket_ChangesStatusToBoarded()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var fixedNow = new DateTime(2026, 12, 2, 10, 0, 0);

            var ticket = new Ticket
            {
                TicketCode = "TK20261017003",
                CustomerName = "Trần Thị Hợp Lệ",
                CustomerPhone = "0901234567",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "A05",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                DepartureTime = fixedNow.AddHours(3)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => fixedNow);
            var result = await service.ProcessCheckInAsync("QLVT|MAVE:TK20261017003|TUYEN:HN-DN|GHE:A05", "NhanVienSo1");

            Assert.True(result.Success);
            Assert.Equal(CheckInStatus.Success, result.Status);
            Assert.Equal("A05", result.SeatNumber);
            Assert.Equal("Trần Thị Hợp Lệ", result.CustomerName);
            Assert.Equal("NhanVienSo1", result.CheckedInBy);

            // Kiểm tra trạng thái trong DB đã chuyển thành Boarded
            var updatedTicket = await db.Tickets.FindAsync(ticket.Id);
            Assert.NotNull(updatedTicket);
            Assert.Equal("Boarded", updatedTicket.TicketStatus);
            Assert.Equal("NhanVienSo1", updatedTicket.UpdatedBy);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketIsTomorrow_ReturnsWrongDate()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var fixedNow = new DateTime(2026, 12, 2, 10, 0, 0);

            var ticket = new Ticket
            {
                TicketCode = "TK_TOMORROW_01",
                CustomerName = "Nguyễn Văn Mai",
                CustomerPhone = "0901234567",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "A06",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                DepartureTime = fixedNow.AddDays(1)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => fixedNow);
            var result = await service.ProcessCheckInAsync("TK_TOMORROW_01", "Staff01");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.WrongDate, result.Status);
            Assert.Contains("HÔM SAU", result.Message);
            Assert.Equal("Booked", (await db.Tickets.FindAsync(ticket.Id))!.TicketStatus);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketIsTodayButPastDeparture_ReturnsExpired()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var fixedNow = new DateTime(2026, 12, 2, 12, 30, 0);

            var ticket = new Ticket
            {
                TicketCode = "TK_EXPIRED_01",
                CustomerName = "Phạm Văn Trễ",
                CustomerPhone = "0901234567",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "A07",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                DepartureTime = new DateTime(2026, 12, 2, 10, 0, 0)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => fixedNow);
            var result = await service.ProcessCheckInAsync("TK_EXPIRED_01", "Staff01");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.Expired, result.Status);
            Assert.Contains("ĐÃ QUA GIỜ", result.Message);
            Assert.Equal("Booked", (await db.Tickets.FindAsync(ticket.Id))!.TicketStatus);
        }

        [Fact]
        public async Task GetTodayTripCheckInStatsAsync_AggregatesCountsPerTrip()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var fixedNow = new DateTime(2026, 12, 2, 10, 0, 0);
            var dep1 = new DateTime(2026, 12, 2, 14, 0, 0);

            db.Schedules.Add(new Schedule
            {
                ScheduleCode = "SCH-STATS-01",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep1,
                EstimatedArrivalTime = dep1.AddHours(3),
                Status = "Scheduled"
            });

            db.Tickets.AddRange(
                new Ticket { TicketCode = "TK_S1", CustomerName = "K1", RouteId = 1, VehicleId = 1, SeatNumber = "A01", Price = 100000, PaymentStatus = "Paid", TicketStatus = "Boarded", DepartureTime = dep1 },
                new Ticket { TicketCode = "TK_S2", CustomerName = "K2", RouteId = 1, VehicleId = 1, SeatNumber = "A02", Price = 100000, PaymentStatus = "Paid", TicketStatus = "Booked", DepartureTime = dep1 },
                new Ticket { TicketCode = "TK_S3", CustomerName = "K3", RouteId = 1, VehicleId = 1, SeatNumber = "A03", Price = 100000, PaymentStatus = "Pending", TicketStatus = "Booked", DepartureTime = dep1 },
                new Ticket { TicketCode = "TK_S4", CustomerName = "K4", RouteId = 1, VehicleId = 1, SeatNumber = "A04", Price = 100000, PaymentStatus = "Paid", TicketStatus = "Cancelled", DepartureTime = dep1 }
            );
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => fixedNow);
            var stats = await service.GetTodayTripCheckInStatsAsync();

            var stat = Assert.Single(stats);
            Assert.Equal("SCH-STATS-01", stat.ScheduleCode);
            Assert.Equal(2, stat.PaidTicketsCount);
            Assert.Equal(1, stat.CheckedInCount);
            Assert.Equal(1, stat.PendingCheckInCount);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketAlreadyBoarded_ReturnsAlreadyBoardedStatus()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK20261017004",
                CustomerName = "Đặng Văn Đã Lên",
                CustomerPhone = "0933221100",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "B01",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Boarded",
                DepartureTime = DateTime.UtcNow.AddDays(1),
                UpdatedAt = DateTime.UtcNow.AddMinutes(-10),
                UpdatedBy = "LoXeCu"
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db);
            var result = await service.ProcessCheckInAsync("TK20261017004", "LoXeMoi");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.AlreadyBoarded, result.Status);
            Assert.Contains("CẢNH BÁO", result.Message);
        }

        [Fact]
        public async Task RevertCheckInAsync_WhenBoarded_RevertsToBooked()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK20261017005",
                CustomerName = "Vũ Quét Nhầm",
                CustomerPhone = "0977889900",
                RouteId = 1,
                VehicleId = 1,
                SeatNumber = "B02",
                Price = 350000,
                PaymentStatus = "Paid",
                TicketStatus = "Boarded",
                DepartureTime = DateTime.UtcNow.AddDays(1)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db);
            bool reverted = await service.RevertCheckInAsync("TK20261017005", "StaffUndo");

            Assert.True(reverted);

            var dbTicket = await db.Tickets.FindAsync(ticket.Id);
            Assert.NotNull(dbTicket);
            Assert.Equal("Booked", dbTicket.TicketStatus);
            Assert.Equal("StaffUndo", dbTicket.UpdatedBy);
        }

        [Fact]
        public async Task RevertCheckInAsync_WhenTicketNotBoarded_ReturnsFalse()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK20261017006",
                CustomerName = "Vé Chưa Boarded",
                TicketStatus = "Booked"
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db);
            bool reverted = await service.RevertCheckInAsync("TK20261017006", "StaffUndo");

            Assert.False(reverted);
        }

        [Fact]
        public async Task GetTodayCheckedInTicketsAsync_ReturnsOnlyBoardedTickets()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            db.Tickets.AddRange(
                new Ticket
                {
                    TicketCode = "TK_B1",
                    CustomerName = "Khách 1 Đã Lên",
                    RouteId = 1,
                    VehicleId = 1,
                    SeatNumber = "A01",
                    Price = 350000,
                    PaymentStatus = "Paid",
                    TicketStatus = "Boarded",
                    DepartureTime = DateTime.UtcNow
                },
                new Ticket
                {
                    TicketCode = "TK_B2",
                    CustomerName = "Khách 2 Chưa Lên",
                    RouteId = 1,
                    VehicleId = 1,
                    SeatNumber = "A02",
                    Price = 350000,
                    PaymentStatus = "Paid",
                    TicketStatus = "Booked",
                    DepartureTime = DateTime.UtcNow
                },
                new Ticket
                {
                    TicketCode = "TK_B3",
                    CustomerName = "Khách 3 Bị Hủy",
                    RouteId = 1,
                    VehicleId = 1,
                    SeatNumber = "A03",
                    Price = 350000,
                    PaymentStatus = "Paid",
                    TicketStatus = "Cancelled",
                    DepartureTime = DateTime.UtcNow
                }
            );
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db);
            var list = await service.GetTodayCheckedInTicketsAsync();

            Assert.Single(list);
            Assert.Equal("TK_B1", list[0].TicketCode);
            Assert.Equal("Khách 1 Đã Lên", list[0].CustomerName);
        }

        [Fact]
        public async Task ProcessCheckInAsync_AllowsWithin5MinGracePeriod_RejectsAfterGracePeriod()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var departure = new DateTime(2026, 12, 27, 10, 0, 0);

            var ticketWithinGrace = new Ticket
            {
                TicketCode = "TK_GRACE_OK",
                CustomerName = "Khách Trễ 3 Phút",
                CustomerPhone = "0901111111",
                RouteId = 1, VehicleId = 1, SeatNumber = "A01",
                Price = 350000, PaymentStatus = "Paid", TicketStatus = "Booked",
                DepartureTime = departure
            };
            var ticketExpired = new Ticket
            {
                TicketCode = "TK_GRACE_NO",
                CustomerName = "Khách Trễ 6 Phút",
                CustomerPhone = "0901111112",
                RouteId = 1, VehicleId = 1, SeatNumber = "A02",
                Price = 350000, PaymentStatus = "Paid", TicketStatus = "Booked",
                DepartureTime = departure
            };
            db.Tickets.AddRange(ticketWithinGrace, ticketExpired);
            await db.SaveChangesAsync();

            var withinService = new PassengerCheckInService(db, () => departure.AddMinutes(3));
            var okResult = await withinService.ProcessCheckInAsync("TK_GRACE_OK", "Staff01");
            Assert.True(okResult.Success, okResult.Message);
            Assert.Equal(CheckInStatus.Success, okResult.Status);

            var lateService = new PassengerCheckInService(db, () => departure.AddMinutes(6));
            var lateResult = await lateService.ProcessCheckInAsync("TK_GRACE_NO", "Staff01");
            Assert.False(lateResult.Success);
            Assert.Equal(CheckInStatus.Expired, lateResult.Status);
            Assert.Contains("ân hạn", lateResult.Message);
        }

        [Fact]
        public async Task ProcessCheckInAsync_MidnightNextDayTrip_AllowsWithin60MinWindow_RejectsEarlier()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var midnightDep = new DateTime(2026, 12, 28, 0, 15, 0);

            var ticket = new Ticket
            {
                TicketCode = "TK_MIDNIGHT",
                CustomerName = "Khách Chuyến 00h15",
                CustomerPhone = "0901111113",
                RouteId = 1, VehicleId = 1, SeatNumber = "A03",
                Price = 350000, PaymentStatus = "Paid", TicketStatus = "Booked",
                DepartureTime = midnightDep
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            // Trước 2h15 (> 60 phút) -> WrongDate
            var tooEarly = await new PassengerCheckInService(db, () => new DateTime(2026, 12, 27, 22, 0, 0))
                .ProcessCheckInAsync("TK_MIDNIGHT", "Staff01");
            Assert.False(tooEarly.Success);
            Assert.Equal(CheckInStatus.WrongDate, tooEarly.Status);

            // Trước 45 phút (<= 60 phút) -> cho phép check-in qua mốc 0h
            var allowed = await new PassengerCheckInService(db, () => new DateTime(2026, 12, 27, 23, 30, 0))
                .ProcessCheckInAsync("TK_MIDNIGHT", "Staff01");
            Assert.True(allowed.Success, allowed.Message);
            Assert.Equal(CheckInStatus.Success, allowed.Status);
            Assert.Equal("Boarded", (await db.Tickets.FindAsync(ticket.Id))!.TicketStatus);
        }

        [Fact]
        public async Task ProcessCheckInAsync_WhenTicketCompleted_ReturnsExpiredAndLeavesCompleted()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var now = new DateTime(2026, 12, 27, 10, 0, 0);

            var ticket = new Ticket
            {
                TicketCode = "TK_COMPLETED",
                CustomerName = "Khách Hoàn Thành",
                CustomerPhone = "0901111114",
                RouteId = 1, VehicleId = 1, SeatNumber = "A04",
                Price = 350000, PaymentStatus = "Paid", TicketStatus = "Completed",
                DepartureTime = now.AddHours(1)
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var result = await new PassengerCheckInService(db, () => now)
                .ProcessCheckInAsync("TK_COMPLETED", "Staff01");

            Assert.False(result.Success);
            Assert.Equal(CheckInStatus.Expired, result.Status);
            Assert.Equal("Completed", (await db.Tickets.FindAsync(ticket.Id))!.TicketStatus);
        }

        [Fact]
        public async Task CheckIn_SecondScan_RevertLowercaseOrQr_ReCheckIn_UpdatesStatsCorrectly()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var now = new DateTime(2026, 12, 27, 8, 0, 0);
            var dep = new DateTime(2026, 12, 27, 11, 0, 0);

            db.Schedules.Add(new Schedule
            {
                ScheduleCode = "SCH-CYCLE-01",
                RouteId = 1, VehicleId = 1,
                DepartureTime = dep, EstimatedArrivalTime = dep.AddHours(4),
                Status = "Scheduled"
            });
            db.Tickets.Add(new Ticket
            {
                TicketCode = "C7Y9L2",
                CustomerName = "Khách Hoàn Tác",
                CustomerPhone = "0901111115",
                RouteId = 1, VehicleId = 1, SeatNumber = "A05",
                Price = 350000, PaymentStatus = "Paid", TicketStatus = "Booked",
                DepartureTime = dep.AddMinutes(10) // lệch phút trong cùng giờ vẫn khớp schedule
            });
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => now);

            var first = await service.ProcessCheckInAsync("c7y9l2", "StaffA");
            Assert.True(first.Success);
            var statAfterFirst = Assert.Single(await service.GetTodayTripCheckInStatsAsync());
            Assert.Equal(1, statAfterFirst.PaidTicketsCount);
            Assert.Equal(1, statAfterFirst.CheckedInCount);

            var second = await service.ProcessCheckInAsync("QLVT|MAVE:C7Y9L2", "StaffB");
            Assert.False(second.Success);
            Assert.Equal(CheckInStatus.AlreadyBoarded, second.Status);

            bool reverted = await service.RevertCheckInAsync("c7y9l2", "StaffUndo");
            Assert.True(reverted);
            var statAfterRevert = Assert.Single(await service.GetTodayTripCheckInStatsAsync());
            Assert.Equal(0, statAfterRevert.CheckedInCount);

            var reCheckIn = await service.ProcessCheckInAsync("C7Y9L2", "StaffC");
            Assert.True(reCheckIn.Success);
            Assert.Equal("StaffC", reCheckIn.CheckedInBy);
            Assert.Equal(1, Assert.Single(await service.GetTodayTripCheckInStatsAsync()).CheckedInCount);
        }

        [Fact]
        public async Task GetTodayCheckedInTicketsAsync_DoesNotLeakYesterdayBetween00And07_AndDoesNotTruncateAt100()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            // 02:30 sáng giờ cục bộ (trong khoảng 00:00-07:00 UTC+7, lúc UTC vẫn là ngày hôm qua)
            var earlyToday = new DateTime(2026, 12, 27, 2, 30, 0);
            var yesterday = new DateTime(2026, 12, 26, 20, 0, 0);

            db.Tickets.Add(new Ticket
            {
                TicketCode = "YEST01",
                CustomerName = "Khách Hôm Qua",
                CustomerPhone = "0900000000",
                RouteId = 1, VehicleId = 1, SeatNumber = "A01",
                Price = 350000, PaymentStatus = "Paid", TicketStatus = "Boarded",
                DepartureTime = yesterday,
                UpdatedAt = DateTime.UtcNow.AddHours(-6)
            });

            for (int i = 1; i <= 125; i++)
            {
                db.Tickets.Add(new Ticket
                {
                    TicketCode = $"TD{i:D4}",
                    CustomerName = $"Khách Hôm Nay {i}",
                    CustomerPhone = $"091000{i:D4}",
                    RouteId = 1, VehicleId = 1, SeatNumber = "A02",
                    Price = 350000, PaymentStatus = "Paid", TicketStatus = "Boarded",
                    DepartureTime = earlyToday.AddHours(6),
                    UpdatedAt = DateTime.UtcNow.AddMinutes(-i)
                });
            }
            await db.SaveChangesAsync();

            var service = new PassengerCheckInService(db, () => earlyToday);
            var list = await service.GetTodayCheckedInTicketsAsync();

            Assert.Equal(125, list.Count);
            Assert.DoesNotContain(list, x => x.TicketCode == "YEST01");
        }
    }
}
