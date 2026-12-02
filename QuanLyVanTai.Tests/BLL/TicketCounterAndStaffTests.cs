using Core.Security;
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
    }
}
