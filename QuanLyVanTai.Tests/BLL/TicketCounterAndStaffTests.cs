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
        }

        [Fact]
        public async Task UpdateTicketAsync_UpdatesPhoneAndEmail()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);

            var ticket = new Ticket
            {
                TicketCode = "TK_EDIT_001",
                CustomerName = "Nguyễn Văn A",
                CustomerPhone = "0901111111",
                CustomerEmail = "old@mail.com",
                SeatNumber = "A01",
                Price = 350000,
                DepartureTime = DateTime.Now.AddDays(1),
                PaymentStatus = "Paid",
                TicketStatus = "Booked",
                RouteId = 1,
                VehicleId = 1
            };
            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            var service = new TicketService(db);
            ticket.CustomerPhone = "0909999999";
            ticket.CustomerEmail = "new.customer@gmail.com";

            var (ok, _) = await service.UpdateTicketAsync(ticket);

            Assert.True(ok);
            var reloaded = await db.Tickets.FindAsync(ticket.Id);
            Assert.NotNull(reloaded);
            Assert.Equal("0909999999", reloaded.CustomerPhone);
            Assert.Equal("new.customer@gmail.com", reloaded.CustomerEmail);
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
    }
}
