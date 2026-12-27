using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class DashboardServiceTests
    {
        [Fact]
        public async Task GetSummaryAsync_ReturnsAccurateTotalsAndTodayStats()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var route1 = new Route { Id = 1, RouteCode = "R1", RouteName = "Hà Nội - Hải Phòng", DistanceKm = 100, EstimatedHours = 2, BasePrice = 150000, Status = "Active" };
                var route2 = new Route { Id = 2, RouteCode = "R2", RouteName = "Hà Nội - Đà Nẵng", DistanceKm = 700, EstimatedHours = 14, BasePrice = 450000, Status = "Active" };
                var vehicle1 = new Vehicle { Id = 1, LicensePlate = "29B-111.11", TotalSeats = 29, Status = "Ready" };

                db.Routes.AddRange(route1, route2);
                db.Vehicles.Add(vehicle1);

                var today = DateTime.Today;
                db.Tickets.AddRange(
                    new Ticket { TicketCode = "TK01", CustomerName = "A", CustomerPhone = "091", SeatNumber = "1", Price = 150000, DepartureTime = today.AddHours(8), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { TicketCode = "TK02", CustomerName = "B", CustomerPhone = "092", SeatNumber = "2", Price = 450000, DepartureTime = today.AddHours(9), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 2, VehicleId = 1 },
                    new Ticket { TicketCode = "TK03", CustomerName = "C", CustomerPhone = "093", SeatNumber = "3", Price = 150000, DepartureTime = today.AddDays(-2), PaymentStatus = "Paid", TicketStatus = "Completed", RouteId = 1, VehicleId = 1 },
                    new Ticket { TicketCode = "TK04", CustomerName = "D", CustomerPhone = "094", SeatNumber = "4", Price = 200000, DepartureTime = today.AddHours(10), PaymentStatus = "Pending", TicketStatus = "Cancelled", RouteId = 1, VehicleId = 1 } // Ignored
                );
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));

            // Act
            var summary = await service.GetSummaryAsync();

            // Assert
            Assert.Equal(750000m, summary.TotalRevenue); // 150k + 450k + 150k
            Assert.Equal(3, summary.TotalTickets);
            Assert.Equal(2, summary.ActiveRoutes);
            Assert.Equal(1, summary.ActiveVehicles);
            Assert.Equal(600000m, summary.TodayRevenue); // TK01 + TK02
            Assert.Equal(2, summary.TodayTickets);
        }

        [Fact]
        public async Task GetRevenueByDateAsync_ReturnsContinuousDailySeries()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            var today = DateTime.Today;
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var route = new Route { Id = 1, RouteCode = "R1", RouteName = "HN-HP", DistanceKm = 100, EstimatedHours = 2, BasePrice = 100000, Status = "Active" };
                var vehicle = new Vehicle { Id = 1, LicensePlate = "29B-111", TotalSeats = 29, Status = "Ready" };
                db.Routes.Add(route);
                db.Vehicles.Add(vehicle);

                db.Tickets.AddRange(
                    new Ticket { TicketCode = "TK01", CustomerName = "A", CustomerPhone = "091", SeatNumber = "1", Price = 100000, DepartureTime = today.AddDays(-2).AddHours(8), PaymentStatus = "Paid", TicketStatus = "Completed", RouteId = 1, VehicleId = 1 },
                    new Ticket { TicketCode = "TK02", CustomerName = "B", CustomerPhone = "092", SeatNumber = "2", Price = 100000, DepartureTime = today.AddHours(8), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 }
                );
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));

            // Act: 3 days range: today-2 to today
            var list = await service.GetRevenueByDateAsync(today.AddDays(-2), today);

            // Assert
            Assert.Equal(3, list.Count);
            Assert.Equal(100000m, list[0].Revenue); // today - 2
            Assert.Equal(0m, list[1].Revenue);      // today - 1
            Assert.Equal(100000m, list[2].Revenue); // today
        }

        [Fact]
        public async Task GetRevenueByRouteAsync_ReturnsGroupedRouteRevenueAndPercentages()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var r1 = new Route { Id = 1, RouteCode = "R1", RouteName = "Tuyến 1", DistanceKm = 100, EstimatedHours = 2, BasePrice = 100000, Status = "Active" };
                var r2 = new Route { Id = 2, RouteCode = "R2", RouteName = "Tuyến 2", DistanceKm = 200, EstimatedHours = 4, BasePrice = 300000, Status = "Active" };
                var v = new Vehicle { Id = 1, LicensePlate = "29B-111", TotalSeats = 29, Status = "Ready" };
                db.Routes.AddRange(r1, r2);
                db.Vehicles.Add(v);

                db.Tickets.AddRange(
                    new Ticket { TicketCode = "TK01", CustomerName = "A", CustomerPhone = "091", SeatNumber = "1", Price = 100000, DepartureTime = DateTime.Today, PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { TicketCode = "TK02", CustomerName = "B", CustomerPhone = "092", SeatNumber = "2", Price = 300000, DepartureTime = DateTime.Today, PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 2, VehicleId = 1 }
                );
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));

            // Act
            var routes = await service.GetRevenueByRouteAsync();

            // Assert
            Assert.Equal(2, routes.Count);
            Assert.Equal("Tuyến 2", routes[0].RouteName); // Sorted desc by revenue (300k > 100k)
            Assert.Equal(300000m, routes[0].Revenue);
            Assert.Equal(75.0, routes[0].Percentage);
            Assert.Equal("Tuyến 1", routes[1].RouteName);
            Assert.Equal(100000m, routes[1].Revenue);
            Assert.Equal(25.0, routes[1].Percentage);
        }

        [Fact]
        public async Task GetRecentTransactionsAsync_ReturnsOrderedRecentTickets()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                var r1 = new Route { Id = 1, RouteCode = "R1", RouteName = "Tuyến 1", DistanceKm = 100, EstimatedHours = 2, BasePrice = 100000, Status = "Active" };
                var v = new Vehicle { Id = 1, LicensePlate = "29B-111", TotalSeats = 29, Status = "Ready" };
                db.Routes.Add(r1);
                db.Vehicles.Add(v);

                db.Tickets.AddRange(
                    new Ticket { Id = 1, TicketCode = "TK01", CustomerName = "A", CustomerPhone = "091", SeatNumber = "1", Price = 100000, DepartureTime = DateTime.Today, PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { Id = 2, TicketCode = "TK02", CustomerName = "B", CustomerPhone = "092", SeatNumber = "2", Price = 100000, DepartureTime = DateTime.Today, PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 }
                );
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));

            // Act
            var transactions = await service.GetRecentTransactionsAsync(5);

            // Assert
            Assert.Equal(2, transactions.Count);
            Assert.Equal("TK02", transactions[0].TicketCode); // id 2 first
        }

        [Fact]
        public async Task SwappedDateRange_FromGreaterThanTo_ProducesConsistentResultsAcrossAllMethods()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                db.Routes.Add(new Route { Id = 1, RouteCode = "HN-DN", RouteName = "Hà Nội - Đà Nẵng", DistanceKm = 760, EstimatedHours = 14, BasePrice = 380000, Status = "Active" });
                db.Vehicles.Add(new Vehicle { Id = 1, LicensePlate = "43B-555.88", TotalSeats = 32, Status = "Ready" });

                db.Tickets.AddRange(
                    new Ticket { TicketCode = "T1", CustomerName = "A", CustomerPhone = "091", SeatNumber = "01", Price = 380000, DepartureTime = new DateTime(2026, 12, 12, 8, 0, 0), PaymentStatus = "Paid", TicketStatus = "Completed", RouteId = 1, VehicleId = 1 },
                    new Ticket { TicketCode = "T2", CustomerName = "B", CustomerPhone = "092", SeatNumber = "02", Price = 380000, DepartureTime = new DateTime(2026, 12, 18, 20, 0, 0), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { TicketCode = "T3_OUT", CustomerName = "C", CustomerPhone = "093", SeatNumber = "03", Price = 380000, DepartureTime = new DateTime(2026, 12, 25, 9, 0, 0), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 }
                );
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));
            var fromNormal = new DateTime(2026, 12, 10);
            var toNormal = new DateTime(2026, 12, 20);

            var sumNormal = await service.GetSummaryAsync(fromNormal, toNormal);
            var sumSwapped = await service.GetSummaryAsync(toNormal, fromNormal);

            var dateNormal = await service.GetRevenueByDateAsync(fromNormal, toNormal);
            var dateSwapped = await service.GetRevenueByDateAsync(toNormal, fromNormal);

            var routeNormal = await service.GetRevenueByRouteAsync(fromNormal, toNormal);
            var routeSwapped = await service.GetRevenueByRouteAsync(toNormal, fromNormal);

            var recentNormal = await service.GetRecentTransactionsAsync(10, fromNormal, toNormal);
            var recentSwapped = await service.GetRecentTransactionsAsync(10, toNormal, fromNormal);

            Assert.Equal(760000m, sumSwapped.TotalRevenue);
            Assert.Equal(sumNormal.TotalRevenue, sumSwapped.TotalRevenue);
            Assert.Equal(sumNormal.TotalTickets, sumSwapped.TotalTickets);
            Assert.Equal(dateNormal.Count, dateSwapped.Count);
            Assert.Equal(dateNormal.Sum(d => d.Revenue), dateSwapped.Sum(d => d.Revenue));
            Assert.Equal(routeNormal.Sum(r => r.Revenue), routeSwapped.Sum(r => r.Revenue));
            Assert.Equal(recentNormal.Count, recentSwapped.Count);
        }

        [Fact]
        public async Task EmptyDateRange_ReturnsZeroMetricsAndFiveActiveFallbackRoutes()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var db = TestDbContextFactory.Create(dbName))
            {
                for (int i = 1; i <= 7; i++)
                {
                    db.Routes.Add(new Route
                    {
                        Id = i,
                        RouteCode = $"R{i:D2}",
                        RouteName = $"Tuyến {i}",
                        DistanceKm = 100,
                        EstimatedHours = 2,
                        BasePrice = 150000,
                        Status = i == 3 ? "Suspended" : "Active"
                    });
                }
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));
            var emptyFrom = new DateTime(2020, 1, 1);
            var emptyTo = new DateTime(2020, 1, 7);

            var sum = await service.GetSummaryAsync(emptyFrom, emptyTo);
            var byDate = await service.GetRevenueByDateAsync(emptyFrom, emptyTo);
            var byRoute = await service.GetRevenueByRouteAsync(emptyFrom, emptyTo);

            Assert.Equal(0m, sum.TotalRevenue);
            Assert.Equal(0, sum.TotalTickets);
            Assert.Equal(6, sum.ActiveRoutes);
            Assert.Equal(7, byDate.Count);
            Assert.All(byDate, d => Assert.Equal(0m, d.Revenue));

            Assert.Equal(5, byRoute.Count);
            Assert.All(byRoute, r =>
            {
                Assert.Equal(0m, r.Revenue);
                Assert.Equal(0, r.TicketCount);
                Assert.Equal(0d, r.Percentage);
                Assert.NotEqual("R03", r.RouteCode); // Suspended route excluded
            });
        }

        [Fact]
        public async Task TicketStatusTransitions_AndDepartureTimeFilter_UpdateRevenueAccurately()
        {
            var dbName = Guid.NewGuid().ToString();
            var targetDay = new DateTime(2026, 12, 25);

            using (var db = TestDbContextFactory.Create(dbName))
            {
                db.Routes.Add(new Route { Id = 1, RouteCode = "R1", RouteName = "HN-SG", DistanceKm = 1700, EstimatedHours = 30, BasePrice = 750000, Status = "Active" });
                db.Vehicles.Add(new Vehicle { Id = 1, LicensePlate = "29B-678.90", TotalSeats = 24, Status = "Ready" });

                db.Tickets.AddRange(
                    // Vé 1..4 đều khởi hành ngày 25/12 nhưng thanh toán/tạo ở tháng trước (kiểm tra lọc theo DepartureTime)
                    new Ticket { Id = 1, TicketCode = "T_KEEP", CustomerName = "A", CustomerPhone = "091", SeatNumber = "1", Price = 750000, CreatedAt = new DateTime(2026, 11, 1), DepartureTime = targetDay.AddHours(8), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { Id = 2, TicketCode = "T_TO_CANCEL", CustomerName = "B", CustomerPhone = "092", SeatNumber = "2", Price = 750000, CreatedAt = new DateTime(2026, 11, 1), DepartureTime = targetDay.AddHours(10), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { Id = 3, TicketCode = "T_TO_REFUND", CustomerName = "C", CustomerPhone = "093", SeatNumber = "3", Price = 500000, CreatedAt = new DateTime(2026, 11, 1), DepartureTime = targetDay.AddHours(14), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    new Ticket { Id = 4, TicketCode = "T_TO_PENDING", CustomerName = "D", CustomerPhone = "094", SeatNumber = "4", Price = 400000, CreatedAt = new DateTime(2026, 11, 1), DepartureTime = targetDay.AddHours(20), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 },
                    // Vé tạo ngày 25/12 nhưng khởi hành năm sau -> không được tính vào ngày 25/12
                    new Ticket { Id = 5, TicketCode = "T_OTHER_DEP", CustomerName = "E", CustomerPhone = "095", SeatNumber = "5", Price = 900000, CreatedAt = targetDay.AddHours(9), DepartureTime = new DateTime(2027, 1, 5, 8, 0, 0), PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1 }
                );
                await db.SaveChangesAsync();
            }

            var service = new DashboardService(() => TestDbContextFactory.Create(dbName));

            // Ban đầu: 4 vé khởi hành ngày 25/12 đều Paid -> 2.400.000 VNĐ
            var initial = await service.GetSummaryAsync(targetDay, targetDay);
            Assert.Equal(2_400_000m, initial.TotalRevenue);
            Assert.Equal(4, initial.TotalTickets);

            // Chuyển T2 -> Cancelled (dù PaymentStatus vẫn Paid), T3 -> Refunded, T4 -> Pending
            using (var db = TestDbContextFactory.Create(dbName))
            {
                db.Tickets.Find(2)!.TicketStatus = "Cancelled";
                db.Tickets.Find(3)!.PaymentStatus = "Refunded";
                db.Tickets.Find(4)!.PaymentStatus = "Pending";
                await db.SaveChangesAsync();
            }

            var after = await service.GetSummaryAsync(targetDay, targetDay);
            var byDate = await service.GetRevenueByDateAsync(targetDay, targetDay);
            var byRoute = await service.GetRevenueByRouteAsync(targetDay, targetDay);
            var drillDate = await service.GetTransactionsByFilterAsync(date: targetDay);
            var drillRoute = await service.GetTransactionsByFilterAsync(date: null, routeId: 1, limit: 100, fromDate: targetDay, toDate: targetDay);

            Assert.Equal(750_000m, after.TotalRevenue);
            Assert.Equal(1, after.TotalTickets);
            Assert.Single(byDate);
            Assert.Equal(750_000m, byDate[0].Revenue);
            Assert.Single(byRoute);
            Assert.Equal(750_000m, byRoute[0].Revenue);
            Assert.Single(drillDate);
            Assert.Equal("T_KEEP", drillDate[0].TicketCode);
            Assert.Single(drillRoute);
            Assert.Equal("T_KEEP", drillRoute[0].TicketCode);
        }
    }
}
