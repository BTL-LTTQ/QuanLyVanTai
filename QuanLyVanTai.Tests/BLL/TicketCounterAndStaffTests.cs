using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class TicketCounterAndStaffTests
    {
        [Fact]
        public async Task TicketStaff_DefaultPermissions_AllowsEditAndExportOnTicketAndExcludesService()
        {
            using var db = TestDbContextFactory.Create();
            var permService = new PermissionService(db);

            var perms = await permService.GetPermissionsByRoleAsync(SystemRoles.TicketStaff);

            Assert.DoesNotContain(perms, p => p.MenuCode == "DichVu");
            var ticketPerm = Assert.Single(perms, p => p.MenuCode == SystemMenus.Ticket);
            Assert.True(ticketPerm.CanView);
            Assert.True(ticketPerm.CanAdd);
            Assert.True(ticketPerm.CanEdit);
            Assert.True(ticketPerm.CanExport);

            var farePerm = Assert.Single(perms, p => p.MenuCode == SystemMenus.TicketFare);
            Assert.True(farePerm.CanView);
            Assert.False(farePerm.CanAdd);
            Assert.False(farePerm.CanEdit);
            Assert.True(farePerm.CanExport);
        }

        [Fact]
        public async Task UpdateTicketAsync_UpdatesCustomerInfoAndKeepsRoutePriceSeatUnchanged()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var originalDeparture = DateTime.Now.AddDays(1);
            var ticket = new Ticket
            {
                TicketCode = "K7M9P2",
                CustomerName = "Nguyễn Văn A",
                CustomerPhone = "0901111111",
                CustomerEmail = "old@mail.com",
                SeatNumber = "A01",
                Price = 350000,
                DepartureTime = originalDeparture,
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                RouteId = 1,
                VehicleId = 1
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new TicketService(db);
            var updatePayload = new Ticket
            {
                Id = ticket.Id,
                CustomerName = "Nguyễn Văn B",
                CustomerPhone = "0909999999",
                CustomerEmail = "new.customer@gmail.com",
                // Cố tình gửi giá/ghế/tuyến khác -> phải bị bỏ qua
                SeatNumber = "B12",
                Price = 999999,
                DepartureTime = originalDeparture.AddDays(3),
                RouteId = 2,
                VehicleId = 2,
                PaymentStatus = "Pending",
                TicketStatus = "Cancelled"
            };

            var (ok, _) = await service.UpdateTicketAsync(updatePayload);

            Assert.True(ok);
            var reloaded = await db.Tickets.FindAsync(ticket.Id);
            Assert.NotNull(reloaded);
            Assert.Equal("Nguyễn Văn B", reloaded.CustomerName);
            Assert.Equal("0909999999", reloaded.CustomerPhone);
            Assert.Equal("new.customer@gmail.com", reloaded.CustomerEmail);
            Assert.Equal("A01", reloaded.SeatNumber);
            Assert.Equal(350000, reloaded.Price);
            Assert.Equal(1, reloaded.RouteId);
            Assert.Equal(1, reloaded.VehicleId);
            Assert.Equal("Paid", reloaded.PaymentStatus);
            Assert.Equal("Booked", reloaded.TicketStatus);
            Assert.Equal(originalDeparture, reloaded.DepartureTime);
        }

        [Fact]
        public async Task CancelTicketAsync_PaidTicketByStaff_RefundsAndCancels()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK_PAID_CANCEL_01",
                CustomerName = "Trần Thị Thanh Toán",
                CustomerPhone = "0912345678",
                SeatNumber = "A02",
                Price = 350000,
                DepartureTime = DateTime.Now.AddMinutes(30), // Dưới 1h vẫn hủy được tại quầy
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                RouteId = 1,
                VehicleId = 1
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new TicketService(db);

            // Khách tự hủy dưới 1h -> bị chặn
            var (custOk, _) = await service.CancelTicketAsync(ticket.Id, isStaffCounterCancel: false);
            Assert.False(custOk);

            // Nhân viên bán vé hủy tại quầy -> thành công + chuyển Refunded
            var (staffOk, msg) = await service.CancelTicketAsync(ticket.Id, isStaffCounterCancel: true);
            Assert.True(staffOk);
            Assert.Contains("hoàn tiền", msg);

            var updated = await db.Tickets.FindAsync(ticket.Id);
            Assert.Equal("Cancelled", updated!.TicketStatus);
            Assert.Equal("Refunded", updated.PaymentStatus);
        }

        [Fact]
        public async Task BookCounterReservationAndConfirmPayment_TransitionsPendingToPaid()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var bookingService = new CustomerBookingService(db);
            var bookingResult = await bookingService.BookTicketsAsync(new BookingRequestDto
            {
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = DateTime.Now.AddHours(4),
                CustomerName = "Khách Đặt Giữ Chỗ",
                CustomerPhone = "0988776655",
                CustomerEmail = "giucho@vantai.com",
                SelectedSeats = ["A08"],
                PaymentMethod = "Đặt giữ chỗ tại quầy",
                PaymentStatus = "Pending"
            });

            Assert.True(bookingResult.Success);
            int ticketId = Assert.Single(bookingResult.CreatedTicketIds);

            var ticketService = new TicketService(db);
            var (paidOk, _) = await ticketService.ConfirmCounterPaymentAsync(ticketId);
            Assert.True(paidOk);

            var updated = await db.Tickets.FindAsync(ticketId);
            Assert.Equal("Paid", updated!.PaymentStatus);
        }

        [Fact]
        public async Task RouteFare_GetAndUpdateBasePrice_UpdatesRouteFareOnly()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            db.Tickets.Add(new Ticket
            {
                TicketCode = "F7R2X4",
                CustomerName = "Khách Giá Cũ",
                CustomerPhone = "0912345678",
                SeatNumber = "A01",
                Price = 350000,
                DepartureTime = DateTime.Now.AddDays(1),
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                RouteId = 1,
                VehicleId = 1
            });
            await db.SaveChangesAsync();

            var routeService = new RouteManagementService(db);
            var fares = await routeService.GetFareTableAsync();
            Assert.NotEmpty(fares);

            var updated = await routeService.UpdateRouteFareAsync(1, 420000m, "Active", "admin");
            Assert.Equal(420000m, updated.BasePrice);

            var route = await db.Routes.FindAsync(1);
            Assert.Equal(420000m, route!.BasePrice);

            var existingTicket = db.Tickets.Single(t => t.TicketCode == "F7R2X4");
            Assert.Equal(350000m, existingTicket.Price);
        }

        [Fact]
        public async Task CreateTicketAsync_RejectsDuplicateSeatEvenWithDifferentMinutesInSameHourAndCase()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var service = new TicketService(db);
            var baseDeparture = DateTime.Today.AddDays(2).AddHours(11).AddMinutes(55).AddSeconds(47);

            var first = await service.CreateTicketAsync(new Ticket
            {
                CustomerName = "Khách Một",
                CustomerPhone = "0901234567",
                SeatNumber = "a01",
                Price = 350000m,
                DepartureTime = baseDeparture,
                RouteId = 1,
                VehicleId = 1,
                PaymentStatus = "Paid",
                TicketStatus = "Booked"
            });
            Assert.True(first.Success, first.Message);
            Assert.Equal("A01", first.Ticket!.SeatNumber);

            var dup = await service.CreateTicketAsync(new Ticket
            {
                CustomerName = "Khách Hai",
                CustomerPhone = "0907654321",
                SeatNumber = " A01 ",
                Price = 350000m,
                DepartureTime = baseDeparture.AddSeconds(42), // sang phút 11:56 nhưng vẫn cùng khung giờ 11h
                RouteId = 1,
                VehicleId = 1,
                PaymentStatus = "Pending",
                TicketStatus = "Booked"
            });
            Assert.False(dup.Success);
            Assert.Contains("A01", dup.Message);
        }

        [Fact]
        public async Task CreateTicketAsync_AllowsRebookingSeatAfterCancel()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var service = new TicketService(db);
            var dep = DateTime.Today.AddDays(2).AddHours(10);

            var first = await service.CreateTicketAsync(new Ticket
            {
                CustomerName = "Khách Hủy",
                CustomerPhone = "0901234567",
                SeatNumber = "A03",
                Price = 350000m,
                DepartureTime = dep,
                RouteId = 1,
                VehicleId = 1,
                PaymentStatus = "Pending",
                TicketStatus = "Booked"
            });
            Assert.True(first.Success);

            var (cancelOk, _) = await service.CancelTicketAsync(first.Ticket!.Id, isStaffCounterCancel: true);
            Assert.True(cancelOk);
            Assert.Equal("Pending", (await db.Tickets.FindAsync(first.Ticket.Id))!.PaymentStatus);

            var rebook = await service.CreateTicketAsync(new Ticket
            {
                CustomerName = "Khách Đặt Lại",
                CustomerPhone = "0909876543",
                SeatNumber = "A03",
                Price = 350000m,
                DepartureTime = dep,
                RouteId = 1,
                VehicleId = 1,
                PaymentStatus = "Paid",
                TicketStatus = "Booked"
            });
            Assert.True(rebook.Success, rebook.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-150000)]
        public async Task CreateTicketAsync_RejectsZeroOrNegativePrice(decimal invalidPrice)
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var service = new TicketService(db);

            var result = await service.CreateTicketAsync(new Ticket
            {
                CustomerName = "Khách Giá Lỗi",
                CustomerPhone = "0901234567",
                SeatNumber = "A04",
                Price = invalidPrice,
                DepartureTime = DateTime.Now.AddDays(1),
                RouteId = 1,
                VehicleId = 1
            });

            Assert.False(result.Success);
            Assert.Contains("lớn hơn 0", result.Message);
        }

        [Fact]
        public async Task CreateTicketAsync_RejectsPastDepartureTime()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var service = new TicketService(db);

            var result = await service.CreateTicketAsync(new Ticket
            {
                CustomerName = "Khách Quá Khứ",
                CustomerPhone = "0901234567",
                SeatNumber = "A05",
                Price = 350000m,
                DepartureTime = DateTime.Now.AddMinutes(-10),
                RouteId = 1,
                VehicleId = 1
            });

            Assert.False(result.Success);
            Assert.Contains("quá khứ", result.Message);
        }

        [Fact]
        public async Task CreateTicketAsync_RejectsInvalidCustomerSeatRouteVehicleMismatch()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            db.Routes.Add(new Route { Id = 2, RouteCode = "HN-HP", RouteName = "Hà Nội - Hải Phòng", BasePrice = 150000m, Status = "Active" });
            db.Vehicles.Add(new Vehicle { Id = 10, LicensePlate = "29B-MT01", VehicleType = "Ghế ngồi", TotalSeats = 29, Status = "Maintenance", RouteId = 1 });
            await db.SaveChangesAsync();

            var service = new TicketService(db);
            var dep = DateTime.Now.AddDays(1);

            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "", CustomerPhone = "0901234567", SeatNumber = "A01", Price = 100000, DepartureTime = dep, RouteId = 1, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "abc", SeatNumber = "A01", Price = 100000, DepartureTime = dep, RouteId = 1, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "0901234567", CustomerEmail = "bad-email", SeatNumber = "A01", Price = 100000, DepartureTime = dep, RouteId = 1, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "0901234567", SeatNumber = " ", Price = 100000, DepartureTime = dep, RouteId = 1, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "0901234567", SeatNumber = "SEAT12345678", Price = 100000, DepartureTime = dep, RouteId = 1, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "0901234567", SeatNumber = "A01", Price = 100000, DepartureTime = dep, RouteId = 999, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "0901234567", SeatNumber = "A01", Price = 100000, DepartureTime = dep, RouteId = 2, VehicleId = 1 })).Success);
            Assert.False((await service.CreateTicketAsync(new Ticket { CustomerName = "A", CustomerPhone = "0901234567", SeatNumber = "A01", Price = 100000, DepartureTime = dep, RouteId = 1, VehicleId = 10 })).Success);
        }

        [Theory]
        [InlineData("Cancelled")]
        [InlineData("Boarded")]
        [InlineData("Completed")]
        public async Task UpdateTicketAsync_BlocksCancelledBoardedCompleted(string status)
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var ticket = new Ticket
            {
                TicketCode = $"UPD_{status}",
                CustomerName = "Khách Gốc",
                CustomerPhone = "0901111111",
                SeatNumber = "A06",
                Price = 350000m,
                DepartureTime = DateTime.Now.AddDays(1),
                PaymentStatus = "Paid",
                TicketStatus = status,
                RouteId = 1,
                VehicleId = 1
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new TicketService(db);
            var (ok, _) = await service.UpdateTicketAsync(new Ticket
            {
                Id = ticket.Id,
                CustomerName = "Khách Đổi",
                CustomerPhone = "0909999999"
            });

            Assert.False(ok);
            Assert.Equal("Khách Gốc", (await db.Tickets.FindAsync(ticket.Id))!.CustomerName);
        }

        [Fact]
        public async Task ConfirmCounterPaymentAsync_BlocksCancelledRefundedCompleted()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var tCancelled = new Ticket { TicketCode = "PAY_C1", CustomerName = "K1", CustomerPhone = "0901111111", SeatNumber = "A01", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Pending", TicketStatus = "Cancelled", RouteId = 1, VehicleId = 1 };
            var tRefunded = new Ticket { TicketCode = "PAY_R1", CustomerName = "K2", CustomerPhone = "0901111112", SeatNumber = "A02", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Refunded", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 };
            var tCompleted = new Ticket { TicketCode = "PAY_D1", CustomerName = "K3", CustomerPhone = "0901111113", SeatNumber = "A03", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Pending", TicketStatus = "Completed", RouteId = 1, VehicleId = 1 };
            db.Tickets.AddRange(tCancelled, tRefunded, tCompleted);
            await db.SaveChangesAsync();

            var service = new TicketService(db);
            Assert.False((await service.ConfirmCounterPaymentAsync(tCancelled.Id)).Success);
            Assert.False((await service.ConfirmCounterPaymentAsync(tRefunded.Id)).Success);
            Assert.False((await service.ConfirmCounterPaymentAsync(tCompleted.Id)).Success);
        }

        [Fact]
        public async Task DeleteTicketAsync_BlocksPaidBoardedCompleted_AllowsPendingOrCancelledRefunded()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var tPaid = new Ticket { TicketCode = "DEL_P1", CustomerName = "K1", CustomerPhone = "0901111111", SeatNumber = "A01", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 };
            var tBoarded = new Ticket { TicketCode = "DEL_B1", CustomerName = "K2", CustomerPhone = "0901111112", SeatNumber = "A02", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Pending", TicketStatus = "Boarded", RouteId = 1, VehicleId = 1 };
            var tCompleted = new Ticket { TicketCode = "DEL_C1", CustomerName = "K3", CustomerPhone = "0901111113", SeatNumber = "A03", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Pending", TicketStatus = "Completed", RouteId = 1, VehicleId = 1 };
            var tPending = new Ticket { TicketCode = "DEL_OK1", CustomerName = "K4", CustomerPhone = "0901111114", SeatNumber = "A04", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Pending", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 };
            var tRefunded = new Ticket { TicketCode = "DEL_OK2", CustomerName = "K5", CustomerPhone = "0901111115", SeatNumber = "A05", Price = 100000, DepartureTime = DateTime.Now.AddDays(1), PaymentStatus = "Refunded", TicketStatus = "Cancelled", RouteId = 1, VehicleId = 1 };
            db.Tickets.AddRange(tPaid, tBoarded, tCompleted, tPending, tRefunded);
            await db.SaveChangesAsync();

            var service = new TicketService(db);

            Assert.False((await service.DeleteTicketAsync(tPaid.Id)).Success);
            Assert.False((await service.DeleteTicketAsync(tBoarded.Id)).Success);
            Assert.False((await service.DeleteTicketAsync(tCompleted.Id)).Success);
            Assert.True((await service.DeleteTicketAsync(tPending.Id)).Success);
            Assert.True((await service.DeleteTicketAsync(tRefunded.Id)).Success);

            Assert.NotNull(await db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tPaid.Id));
            Assert.NotNull(await db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tBoarded.Id));
            Assert.NotNull(await db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tCompleted.Id));
            Assert.Null(await db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tPending.Id));
            Assert.Null(await db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tRefunded.Id));
        }

        [Fact]
        public async Task SearchAndFilterTicketsAsync_ReturnsOver500TicketsAndSupportsCombinedFilters()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            db.Routes.Add(new Route { Id = 2, RouteCode = "HN-HP", RouteName = "Hà Nội - Hải Phòng", BasePrice = 150000m, Status = "Active" });
            db.Vehicles.Add(new Vehicle { Id = 20, LicensePlate = "29B-HP01", VehicleType = "Ghế ngồi", TotalSeats = 29, Status = "Ready", RouteId = 2 });

            var baseDate = new DateTime(2026, 12, 28, 8, 0, 0);
            for (int i = 1; i <= 550; i++)
            {
                db.Tickets.Add(new Ticket
                {
                    TicketCode = $"B{i:D5}",
                    CustomerName = i == 550 ? "Khách Đặc Biệt" : $"Khách {i}",
                    CustomerPhone = i == 550 ? "0999888777" : $"090000{i:D4}",
                    SeatNumber = "A01",
                    Price = i == 550 ? 250000m : 350000m,
                    DepartureTime = baseDate.AddHours(i == 550 ? 0 : i),
                    PaymentStatus = i == 550 ? "Pending" : "Paid",
                    TicketStatus = i == 550 ? "Booked" : "Completed",
                    RouteId = i == 550 ? 2 : 1,
                    VehicleId = i == 550 ? 20 : 1
                });
            }
            await db.SaveChangesAsync();

            var service = new TicketService(db);

            // Không bị cắt ở 500 vé
            var all = await service.SearchAndFilterTicketsAsync(new TicketFilterCriteria());
            Assert.Equal(550, all.Count);

            // Lọc kết hợp nhiều điều kiện
            var combined = await service.SearchAndFilterTicketsAsync(new TicketFilterCriteria
            {
                Keyword = "Đặc Biệt",
                RouteId = "2",
                PaymentStatus = "Pending",
                TicketStatus = "Booked",
                DepartureFrom = baseDate.Date,
                DepartureTo = baseDate.Date,
                MinPrice = 200000m,
                MaxPrice = 300000m
            });
            Assert.Single(combined);
            Assert.Equal("B00550", combined[0].TicketCode);

            // Không khớp -> danh sách rỗng
            var empty = await service.SearchAndFilterTicketsAsync(new TicketFilterCriteria
            {
                Keyword = "KHONG_TON_TAI_99999"
            });
            Assert.Empty(empty);

            // Khoảng ngày đảo ngược -> danh sách rỗng, không crash
            var inverted = await service.SearchAndFilterTicketsAsync(new TicketFilterCriteria
            {
                DepartureFrom = baseDate.Date.AddDays(5),
                DepartureTo = baseDate.Date
            });
            Assert.Empty(inverted);
        }
    }
}
