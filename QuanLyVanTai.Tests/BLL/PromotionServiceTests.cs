using QuanLyVanTai.BLL.DTOs;
using QuanLyVanTai.BLL.Services;
using QuanLyVanTai.DAL.Models;
using QuanLyVanTai.Tests.Helpers;
using Xunit;

namespace QuanLyVanTai.Tests.BLL
{
    public class PromotionServiceTests
    {
        [Theory]
        [InlineData("10", true, true, 10, "10%")]
        [InlineData("15%", true, true, 15, "15%")]
        [InlineData("100", true, true, 100, "100%")]
        [InlineData("12.5%", true, true, 12.5, "12.5%")]
        [InlineData("12,5", true, true, 12.5, "12.5%")]
        [InlineData("150", true, false, 0, "")]
        [InlineData("150%", true, false, 0, "")]
        [InlineData("50.000", true, false, 0, "")]
        [InlineData("0", true, false, 0, "")]
        [InlineData("-5", true, false, 0, "")]
        [InlineData("abc", true, false, 0, "")]
        [InlineData("", true, false, 0, "")]
        [InlineData("50000", false, true, 50000, "50.000")]
        [InlineData("50.000", false, true, 50000, "50.000")]
        [InlineData("50,000đ", false, true, 50000, "50.000")]
        [InlineData("50.000 VNĐ", false, true, 50000, "50.000")]
        [InlineData("10%", false, false, 0, "")]
        [InlineData("0", false, false, 0, "")]
        [InlineData("-5000", false, false, 0, "")]
        [InlineData("abc", false, false, 0, "")]
        [InlineData("12.34", false, false, 0, "")]
        public void TryValidateDiscountValue_ValidatesAndNormalizesProperly(
            string raw, bool isPercent, bool expectedOk, decimal expectedVal, string expectedNormalized)
        {
            bool ok = PromotionService.TryValidateDiscountValue(raw, isPercent, out decimal val, out string norm, out string err);

            Assert.Equal(expectedOk, ok);
            if (expectedOk)
            {
                Assert.Equal(expectedVal, val);
                Assert.Equal(expectedNormalized, norm);
                Assert.Equal(string.Empty, err);
            }
            else
            {
                Assert.NotEmpty(err);
            }
        }

        [Fact]
        public async Task CreateAndUpdatePromotion_RejectsInvalidValues_Duplicates_AndPastDateAutoEnds()
        {
            string dbName = Guid.NewGuid().ToString();
            var service = new PromotionService(() => TestDbContextFactory.Create(dbName));

            // Giá trị rác: 150%, abc, -5, ngày bắt đầu > ngày kết thúc
            var badPercent = await service.CreatePromotionAsync(new Promotion
            {
                Code = "BAD150", Name = "Giảm quá 100%", DiscountType = "Giảm giá %", DiscountValue = "150",
                StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(5), Status = "Đang áp dụng"
            });
            Assert.False(badPercent.Success);

            var badText = await service.CreatePromotionAsync(new Promotion
            {
                Code = "BADTXT", Name = "Chữ rác", DiscountType = "Giảm giá tiền", DiscountValue = "abc",
                StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(5), Status = "Đang áp dụng"
            });
            Assert.False(badText.Success);

            var badNegative = await service.CreatePromotionAsync(new Promotion
            {
                Code = "BADNEG", Name = "Số âm", DiscountType = "Giảm giá %", DiscountValue = "-5",
                StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(5), Status = "Đang áp dụng"
            });
            Assert.False(badNegative.Success);

            var badDates = await service.CreatePromotionAsync(new Promotion
            {
                Code = "BADDATE", Name = "Sai ngày", DiscountType = "Giảm giá %", DiscountValue = "10",
                StartDate = DateTime.Today.AddDays(10), EndDate = DateTime.Today, Status = "Đang áp dụng"
            });
            Assert.False(badDates.Success);

            // Tạo hợp lệ có EndDate ở quá khứ -> Status tự chuyển thành "Đã kết thúc"
            var expiredCreate = await service.CreatePromotionAsync(new Promotion
            {
                Code = "old2025", Name = "Khuyến mãi cũ", DiscountType = "Giảm giá tiền", DiscountValue = "50000",
                StartDate = DateTime.Today.AddDays(-20), EndDate = DateTime.Today.AddDays(-1), Status = "Đang áp dụng"
            });
            Assert.True(expiredCreate.Success);
            Assert.Equal("OLD2025", expiredCreate.Created!.Code);
            Assert.Equal("50.000", expiredCreate.Created.DiscountValue);
            Assert.Equal("Đã kết thúc", expiredCreate.Created.Status);

            // Trùng mã không phân biệt hoa thường -> chặn
            var dupCreate = await service.CreatePromotionAsync(new Promotion
            {
                Code = "OLD2025", Name = "Trùng mã", DiscountType = "Giảm giá %", DiscountValue = "10",
                StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng"
            });
            Assert.False(dupCreate.Success);
        }

        [Fact]
        public async Task UpdatePromotion_BlocksCodeChangeWhenActiveTicketsReferenceIt()
        {
            string dbName = Guid.NewGuid().ToString();
            int promoId;
            using (var db = TestDbContextFactory.Create(dbName))
            {
                await SeedData.SeedBasicAsync(db);
                var promo = new Promotion
                {
                    Code = "USED50K", Name = "KM đang có vé", DiscountType = "Giảm giá tiền", DiscountValue = "50.000",
                    StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng"
                };
                db.Promotions.Add(promo);
                db.Tickets.Add(new Ticket
                {
                    TicketCode = "TK_PROMO", CustomerName = "A", CustomerPhone = "0901234567",
                    SeatNumber = "A01", Price = 300000, DepartureTime = DateTime.Today.AddDays(2),
                    PaymentStatus = "Paid", TicketStatus = "Booked", RouteId = 1, VehicleId = 1,
                    PromotionCode = "USED50K"
                });
                await db.SaveChangesAsync();
                promoId = promo.Id;
            }

            var service = new PromotionService(() => TestDbContextFactory.Create(dbName));
            Assert.Equal(1, await service.CountActiveTicketsUsingPromotionAsync("used50k"));

            // Đổi mã -> bị chặn để bảo toàn lịch sử đối soát
            var renameRes = await service.UpdatePromotionAsync(new Promotion
            {
                Id = promoId, Code = "NEWCODE", Name = "KM đổi mã", DiscountType = "Giảm giá tiền", DiscountValue = "50.000",
                StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng"
            });
            Assert.False(renameRes.Success);

            // Giữ nguyên mã, sửa tên/giá trị -> cho phép
            var editRes = await service.UpdatePromotionAsync(new Promotion
            {
                Id = promoId, Code = "USED50K", Name = "KM cập nhật tên", DiscountType = "Giảm giá tiền", DiscountValue = "60.000",
                StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(20), Status = "Đang áp dụng"
            });
            Assert.True(editRes.Success);

            // Xóa mềm vẫn thành công và giữ nguyên Tickets.PromotionCode
            var delRes = await service.DeletePromotionAsync(promoId);
            Assert.True(delRes.Success);
            using (var db = TestDbContextFactory.Create(dbName))
            {
                Assert.Null(await db.Promotions.FindAsync(promoId));
                var ticket = db.Tickets.Single(t => t.TicketCode == "TK_PROMO");
                Assert.Equal("USED50K", ticket.PromotionCode);
            }
        }

        [Fact]
        public async Task VerifyPromotionAsync_HandlesNotStarted_Expired_InvalidOver100Percent_DecimalComma_And100Percent()
        {
            using var db = TestDbContextFactory.Create();
            db.Promotions.AddRange(
                new Promotion { Code = "FUTURE", Name = "Chưa bắt đầu", DiscountType = "Giảm giá %", DiscountValue = "10%", StartDate = DateTime.Today.AddDays(5), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng" },
                new Promotion { Code = "EXPIRED", Name = "Hết hạn", DiscountType = "Giảm giá %", DiscountValue = "10%", StartDate = DateTime.Today.AddDays(-10), EndDate = DateTime.Today.AddDays(-1), Status = "Đang áp dụng" },
                new Promotion { Code = "OVER100", Name = "Lỗi DB 150%", DiscountType = "Giảm giá %", DiscountValue = "150%", StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng" },
                new Promotion { Code = "COMMA105", Name = "Giảm 10,5%", DiscountType = "Giảm giá %", DiscountValue = "10,5%", StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng" },
                new Promotion { Code = "FREE100", Name = "Miễn phí 100%", DiscountType = "Giảm giá %", DiscountValue = "100%", StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng" },
                new Promotion { Code = "BIGFIX", Name = "Giảm tiền vượt giá vé", DiscountType = "Giảm giá tiền", DiscountValue = "500.000", StartDate = DateTime.Today.AddDays(-1), EndDate = DateTime.Today.AddDays(10), Status = "Đang áp dụng" }
            );
            await db.SaveChangesAsync();

            var booking = new CustomerBookingService(db);

            var future = await booking.VerifyPromotionAsync("FUTURE", 200000);
            Assert.False(future.IsValid);
            Assert.Contains("chưa đến thời gian", future.Message);

            var expired = await booking.VerifyPromotionAsync("EXPIRED", 200000);
            Assert.False(expired.IsValid);
            Assert.Contains("hết hạn", expired.Message);

            var over100 = await booking.VerifyPromotionAsync("OVER100", 200000);
            Assert.False(over100.IsValid);

            var comma = await booking.VerifyPromotionAsync("COMMA105", 1000000);
            Assert.True(comma.IsValid);
            Assert.Equal(105000m, comma.DiscountAmount); // Không bị hiểu nhầm thành 105%

            var free100 = await booking.VerifyPromotionAsync("FREE100", 350000);
            Assert.True(free100.IsValid);
            Assert.Equal(350000m, free100.DiscountAmount);
            Assert.Equal(0m, free100.FinalTotal);

            var bigFix = await booking.VerifyPromotionAsync("BIGFIX", 180000);
            Assert.True(bigFix.IsValid);
            Assert.Equal(180000m, bigFix.DiscountAmount);
            Assert.Equal(0m, bigFix.FinalTotal);
        }

        [Fact]
        public async Task BookTicketsAsync_Fixed50kAcross3Seats_SumsExactlyToFinalAmount_AndBlocksReuse()
        {
            using var db = TestDbContextFactory.Create();
            await SeedData.SeedBasicAsync(db);
            await SeedData.SeedPromotionsAsync(db);

            var booking = new CustomerBookingService(db);
            var dep = DateTime.Today.AddDays(3).AddHours(8);

            // 3 ghế tầng dưới A01, A02, A03 (3 x 350.000 = 1.050.000), giảm 50.000 -> 1.000.000
            var res = await booking.BookTicketsAsync(new BookingRequestDto
            {
                CustomerName = "Khách 3 Ghế",
                CustomerPhone = "0905123456",
                RouteId = 1,
                VehicleId = 1,
                DepartureTime = dep,
                SelectedSeats = ["A01", "A02", "A03"],
                PromotionCode = "GIAM50K",
                AccountId = 10
            });

            Assert.True(res.Success, res.Message);
            Assert.Equal(1_050_000m, res.TotalAmount);
            Assert.Equal(50_000m, res.DiscountAmount);
            Assert.Equal(1_000_000m, res.FinalAmount);

            var tickets = db.Tickets.Where(t => res.CreatedTicketIds.Contains(t.Id)).OrderBy(t => t.SeatNumber).ToList();
            Assert.Equal(3, tickets.Count);
            Assert.Equal(res.FinalAmount, tickets.Sum(t => t.Price));
            Assert.Equal(50_000m, tickets.Sum(t => 350_000m - t.Price));

            // Cùng tài khoản áp lại mã GIAM50K -> bị từ chối vì đã dùng
            var reuse = await booking.VerifyPromotionAsync("GIAM50K", 350_000m, accountId: 10);
            Assert.False(reuse.IsValid);
            Assert.Contains("đã được sử dụng", reuse.Message);
        }
    }
}
