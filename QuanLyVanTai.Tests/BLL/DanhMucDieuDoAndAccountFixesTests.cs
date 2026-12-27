using Core.Helpers;
using Core.Security;
using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Exceptions;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;
using BllValidationException = QuanLyVanTai.BLL.Exceptions.ValidationException;

namespace QuanLyVanTai.Tests.BLL
{
    public class DanhMucDieuDoAndAccountFixesTests
    {
        private static Account MakeAccount(string username, string role, string? email = null, string status = "Active")
        {
            string salt = SecurityHelper.GenerateSalt();
            return new Account
            {
                Username = username,
                FullName = $"Test {username}",
                Email = email,
                Role = role,
                Status = status,
                PasswordSalt = salt,
                PasswordHash = SecurityHelper.HashPassword("password123", salt)
            };
        }

        // ── AccountService ────────────────────────────────────────────────────

        [Fact]
        public async Task AccountService_Create_RejectsDuplicateUsernameDuplicateEmailShortPasswordAndInvalidRole()
        {
            using var db = TestDbContextFactory.Create();
            db.Accounts.Add(MakeAccount("quanly_t1", SystemRoles.Manager, "ql1@test.vn"));
            await db.SaveChangesAsync();

            var svc = new AccountService(db);

            // Trùng username khác hoa thường
            var dupUser = await svc.CreateAccountAsync(MakeAccount("QUANLY_T1", SystemRoles.TicketStaff, "new@test.vn"), "123456");
            Assert.False(dupUser.Success);

            // Trùng email khác hoa thường
            var dupEmail = await svc.CreateAccountAsync(MakeAccount("staff_t1", SystemRoles.TicketStaff, "QL1@TEST.VN"), "123456");
            Assert.False(dupEmail.Success);

            // Mật khẩu ngắn
            var shortPwd = await svc.CreateAccountAsync(MakeAccount("staff_t2", SystemRoles.TicketStaff, "s2@test.vn"), "123");
            Assert.False(shortPwd.Success);

            // Role không hợp lệ
            var badRole = await svc.CreateAccountAsync(MakeAccount("staff_t3", "Admin", "s3@test.vn"), "123456");
            Assert.False(badRole.Success);

            // Tạo hợp lệ cho cả 3 role
            var okCust = await svc.CreateAccountAsync(MakeAccount("cust_t1", SystemRoles.Customer, "c1@test.vn"), "123456");
            Assert.True(okCust.Success);
        }

        [Fact]
        public async Task AccountService_Update_RejectsDuplicateEmailAndClearsLockoutOnUnlock()
        {
            using var db = TestDbContextFactory.Create();
            var m1 = MakeAccount("mgr1", SystemRoles.Manager, "mgr1@test.vn");
            var s1 = MakeAccount("stf1", SystemRoles.TicketStaff, "stf1@test.vn", status: "Locked");
            s1.FailedLoginAttempts = 5;
            s1.LockoutEndTime = DateTime.UtcNow.AddMinutes(30);
            db.Accounts.AddRange(m1, s1);
            await db.SaveChangesAsync();

            UserSession.Login(m1.Id, m1.Username, m1.FullName, m1.Role);
            var svc = new AccountService(db);

            // Đổi email trùng với mgr1 -> bị chặn
            var dup = await svc.UpdateAccountAsync(new Account
            {
                Id = s1.Id,
                Username = s1.Username,
                FullName = s1.FullName,
                Email = "MGR1@TEST.VN",
                Role = SystemRoles.TicketStaff,
                Status = "Locked"
            });
            Assert.False(dup.Success);

            // Mở khóa thủ công -> phải reset LockoutEndTime & FailedLoginAttempts
            var unlock = await svc.UpdateAccountAsync(new Account
            {
                Id = s1.Id,
                Username = s1.Username,
                FullName = s1.FullName,
                Email = s1.Email,
                Role = SystemRoles.TicketStaff,
                Status = "Active"
            });
            Assert.True(unlock.Success);

            var reloaded = await db.Accounts.FindAsync(s1.Id);
            Assert.Equal("Active", reloaded!.Status);
            Assert.Equal(0, reloaded.FailedLoginAttempts);
            Assert.Null(reloaded.LockoutEndTime);
        }

        [Fact]
        public async Task AccountService_ProtectsSelfAndLastManager_AndSoftDeletesPreservingTickets()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var mgr = MakeAccount("onlymgr", SystemRoles.Manager, "onlymgr@test.vn");
            var cust = MakeAccount("delcust", SystemRoles.Customer, "delcust@test.vn");
            db.Accounts.AddRange(mgr, cust);
            await db.SaveChangesAsync();

            db.Tickets.Add(new Ticket
            {
                TicketCode = "ACC_DEL_1",
                CustomerName = "Khách",
                CustomerPhone = "0901234567",
                SeatNumber = "A01",
                Price = 200000m,
                DepartureTime = DateTime.Now.AddDays(1),
                RouteId = 1,
                VehicleId = 1,
                AccountId = cust.Id
            });
            await db.SaveChangesAsync();

            UserSession.Login(mgr.Id, mgr.Username, mgr.FullName, mgr.Role);
            var svc = new AccountService(db);

            // Không cho tự khóa / tự hạ quyền / tự xóa chính mình
            Assert.False((await svc.UpdateAccountAsync(new Account { Id = mgr.Id, Username = mgr.Username, FullName = mgr.FullName, Role = SystemRoles.Manager, Status = "Locked" })).Success);
            Assert.False((await svc.UpdateAccountAsync(new Account { Id = mgr.Id, Username = mgr.Username, FullName = mgr.FullName, Role = SystemRoles.TicketStaff, Status = "Active" })).Success);
            Assert.False((await svc.DeleteAccountAsync(mgr.Id)).Success);

            // Xóa mềm khách hàng đã có vé -> IsDeleted=true và Ticket.AccountId vẫn giữ nguyên
            var del = await svc.DeleteAccountAsync(cust.Id);
            Assert.True(del.Success);
            Assert.Null(await db.Accounts.FirstOrDefaultAsync(a => a.Id == cust.Id));
            var deletedCust = await db.Accounts.IgnoreQueryFilters().FirstOrDefaultAsync(a => a.Id == cust.Id);
            Assert.NotNull(deletedCust);
            Assert.True(deletedCust!.IsDeleted);
            var ticket = await db.Tickets.FirstAsync(t => t.TicketCode == "ACC_DEL_1");
            Assert.Equal(cust.Id, ticket.AccountId);

            // Reset password ngắn bị chặn
            Assert.False((await svc.ResetPasswordAsync(mgr.Id, "123")).Success);
        }

        // ── VehicleManagementService ──────────────────────────────────────────

        [Theory]
        [InlineData("29B-123.45", true)]
        [InlineData("51B-999.66", true)]
        [InlineData("29B-12345", true)]
        [InlineData("88A-88888", true)]
        [InlineData("abc", false)]
        [InlineData("12345", false)]
        [InlineData("29B-@@@", false)]
        [InlineData("", false)]
        public void VehicleManagementService_LicensePlateFormat_ValidatesProperly(string plate, bool expected)
        {
            Assert.Equal(expected, VehicleManagementService.IsValidLicensePlate(plate));
        }

        [Fact]
        public async Task VehicleManagementService_Create_ChecksCatalogSeatsAndDuplicatePlate()
        {
            using var db = TestDbContextFactory.Create();
            var svc = new VehicleManagementService(db);

            // Sai số ghế so với loại xe trong catalog
            await Assert.ThrowsAsync<BllValidationException>(() => svc.CreateVehicleAsync(new VehicleFormDto
            {
                LicensePlate = "29B-111.11",
                VehicleType = "Giường nằm 22 chỗ + WC",
                TotalSeats = 34,
                Status = "Ready"
            }));

            // Đủ 4 loại xe trong catalog
            var plates = new[] { "29B-222.01", "29B-240.01", "29B-320.01", "29B-340.01" };
            for (int i = 0; i < VehicleTypeCatalog.All.Count; i++)
            {
                var info = VehicleTypeCatalog.All[i];
                var created = await svc.CreateVehicleAsync(new VehicleFormDto
                {
                    LicensePlate = plates[i],
                    VehicleType = info.Name,
                    TotalSeats = info.TotalSeats,
                    Status = "Ready"
                });
                Assert.Equal(info.TotalSeats, created.TotalSeats);
            }

            // Trùng biển số khác hoa thường
            await Assert.ThrowsAsync<DuplicateEntityException>(() => svc.CreateVehicleAsync(new VehicleFormDto
            {
                LicensePlate = "29b-222.01",
                VehicleType = "Giường nằm 22 chỗ + WC",
                TotalSeats = 22,
                Status = "Ready"
            }));
        }

        // ── ScheduleService ───────────────────────────────────────────────────

        [Fact]
        public async Task ScheduleService_WithActiveTickets_BlocksIdentityChangeAndCancel_AllowsNotesUpdate()
        {
            using var db = TestDbContextFactory.Create();
            await ScheduleSeedData.SeedAsync(db);
            var svc = new ScheduleService(db);

            var dep = DateTime.Today.AddDays(3).AddHours(8);
            var created = await svc.CreateScheduleAsync(new CreateScheduleDto
            {
                RouteId = 10,
                VehicleId = 10,
                DepartureTime = dep,
                Drivers = [new AssignDriverDto { DriverId = 1, Role = "Primary" }]
            });

            // Tạo vé chưa hủy cho chuyến này
            db.Tickets.Add(new Ticket
            {
                TicketCode = "SCH_TK_1",
                CustomerName = "Khách Test",
                CustomerPhone = "0901234567",
                SeatNumber = "A01",
                Price = 300000m,
                DepartureTime = dep,
                RouteId = 10,
                VehicleId = 10,
                TicketStatus = "Booked",
                PaymentStatus = "Paid"
            });
            await db.SaveChangesAsync();

            // Đổi giờ khởi hành khi đã có vé -> bị chặn
            await Assert.ThrowsAsync<BusinessRuleViolationException>(() => svc.UpdateScheduleAsync(created.Id, new CreateScheduleDto
            {
                RouteId = 10,
                VehicleId = 10,
                DepartureTime = dep.AddHours(2),
                Drivers = [new AssignDriverDto { DriverId = 1, Role = "Primary" }]
            }));

            // Hủy chuyến khi đã có vé -> bị chặn
            await Assert.ThrowsAsync<BusinessRuleViolationException>(() => svc.UpdateScheduleStatusAsync(created.Id, "Cancelled"));

            // Vẫn cho phép cập nhật ghi chú / tài xế
            var updated = await svc.UpdateScheduleAsync(created.Id, new CreateScheduleDto
            {
                RouteId = 10,
                VehicleId = 10,
                DepartureTime = dep,
                Notes = "Cập nhật ghi chú",
                Drivers = [new AssignDriverDto { DriverId = 1, Role = "Primary" }]
            });
            Assert.Equal("Cập nhật ghi chú", updated.Notes);
        }

        // ── RouteManagementService & StationManagementService ─────────────────

        [Theory]
        [InlineData(0)]
        [InlineData(-50000)]
        public async Task RouteManagementService_RejectsZeroOrNegativeBasePrice(decimal price)
        {
            using var db = TestDbContextFactory.Create();
            var svc = new RouteManagementService(db);

            var ex = await Assert.ThrowsAsync<BllValidationException>(() => svc.CreateRouteAsync(new RouteFormDto
            {
                RouteCode = "RT-ZERO",
                RouteName = "Tuyến giá không hợp lệ",
                DistanceKm = 100,
                EstimatedHours = 2,
                BasePrice = price,
                Status = "Active"
            }));
            Assert.Equal("BasePrice", ex.FieldName);
        }

        [Fact]
        public async Task RouteManagementService_RejectsDuplicateCodeOrName_CaseInsensitive()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            var svc = new RouteManagementService(db);

            await Assert.ThrowsAsync<DuplicateEntityException>(() => svc.CreateRouteAsync(new RouteFormDto
            {
                RouteCode = "hn-dn-01",
                RouteName = "Tuyến mới khác tên",
                DistanceKm = 100,
                EstimatedHours = 2,
                BasePrice = 150000,
                Status = "Active"
            }));

            await Assert.ThrowsAsync<DuplicateEntityException>(() => svc.CreateRouteAsync(new RouteFormDto
            {
                RouteCode = "RT-NEW-02",
                RouteName = "hà nội - đà nẵng",
                DistanceKm = 100,
                EstimatedHours = 2,
                BasePrice = 150000,
                Status = "Active"
            }));
        }

        [Fact]
        public async Task StationManagementService_RejectsDuplicateCodeNameAndCoordinates()
        {
            using var db = TestDbContextFactory.Create();
            var svc = new StationManagementService(db);

            await svc.CreateStationAsync(new StationFormDto
            {
                StationCode = "BX-TEST-01",
                StationName = "Bến xe Trung Tâm Test",
                Address = "123 Đường A",
                City = "Hà Nội",
                Status = "Active",
                Latitude = 21.0285,
                Longitude = 105.8542
            });

            // Trùng mã
            await Assert.ThrowsAsync<DuplicateEntityException>(() => svc.CreateStationAsync(new StationFormDto
            {
                StationCode = "bx-test-01",
                StationName = "Bến xe Khác",
                City = "Hà Nội",
                Status = "Active"
            }));

            // Trùng tên
            await Assert.ThrowsAsync<DuplicateEntityException>(() => svc.CreateStationAsync(new StationFormDto
            {
                StationCode = "BX-TEST-02",
                StationName = "bến xe trung tâm test",
                City = "Hà Nội",
                Status = "Active"
            }));

            // Trùng tọa độ GPS
            await Assert.ThrowsAsync<DuplicateEntityException>(() => svc.CreateStationAsync(new StationFormDto
            {
                StationCode = "BX-TEST-03",
                StationName = "Bến xe Tọa Độ Trùng",
                City = "Hà Nội",
                Status = "Active",
                Latitude = 21.02851,
                Longitude = 105.85421
            }));
        }
    }
}
