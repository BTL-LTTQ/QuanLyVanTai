using Microsoft.EntityFrameworkCore;
using QuanLyVanTai.DAL;
using QuanLyVanTai.DAL.Models;

namespace QuanLyVanTai.BLL.Services
{
    // =========================================================================
    // PromotionService — CRUD chương trình khuyến mãi, dữ liệu lưu trong bảng
    // Promotions. Audit trail và xóa mềm được AppDbContext xử lý tự động.
    // =========================================================================

    public class PromotionService
    {
        public async Task<List<Promotion>> GetPromotionListAsync(string? keyword = null, string? status = null)
        {
            using var db = new AppDbContext();

            var query = db.Promotions.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.Name.Contains(keyword) || (p.Code != null && p.Code.Contains(keyword)));

            if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả trạng thái")
                query = query.Where(p => p.Status == status);

            return await query.OrderBy(p => p.StartDate).ToListAsync();
        }

        public async Task<(bool Success, string Message, Promotion? Created)> CreatePromotionAsync(Promotion promotion)
        {
            using var db = new AppDbContext();

            promotion.Code = promotion.Code?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(promotion.Code))
                return (false, "Vui lòng nhập mã khuyến mãi!", null);

            bool duplicated = await db.Promotions.AnyAsync(p => p.Code == promotion.Code);
            if (duplicated)
                return (false, $"Mã khuyến mãi [{promotion.Code}] đã tồn tại!", null);

            db.Promotions.Add(promotion);
            await db.SaveChangesAsync();

            return (true, $"Đã thêm chương trình khuyến mãi [{promotion.Name}]!", promotion);
        }

        public async Task<(bool Success, string Message)> UpdatePromotionAsync(Promotion promotion)
        {
            using var db = new AppDbContext();

            var existing = await db.Promotions.FindAsync(promotion.Id);
            if (existing == null)
                return (false, "Không tìm thấy chương trình khuyến mãi cần sửa!");

            string? code = promotion.Code?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(code))
                return (false, "Vui lòng nhập mã khuyến mãi!");

            bool duplicated = await db.Promotions.AnyAsync(p => p.Code == code && p.Id != promotion.Id);
            if (duplicated)
                return (false, $"Mã khuyến mãi [{code}] đã thuộc chương trình khác!");

            existing.Code = code;
            existing.Name = promotion.Name;
            existing.DiscountType = promotion.DiscountType;
            existing.DiscountValue = promotion.DiscountValue;
            existing.StartDate = promotion.StartDate;
            existing.EndDate = promotion.EndDate;
            existing.Status = promotion.Status;

            await db.SaveChangesAsync();
            return (true, $"Đã cập nhật khuyến mãi [{promotion.Name}]!");
        }

        public async Task<(bool Success, string Message)> DeletePromotionAsync(int promotionId)
        {
            using var db = new AppDbContext();

            var promotion = await db.Promotions.FindAsync(promotionId);
            if (promotion == null)
                return (false, "Không tìm thấy chương trình khuyến mãi cần xóa!");

            db.Promotions.Remove(promotion); // SaveChanges tự chuyển thành xóa mềm
            await db.SaveChangesAsync();

            return (true, $"Đã xóa khuyến mãi [{promotion.Name}]!");
        }
    }
}
