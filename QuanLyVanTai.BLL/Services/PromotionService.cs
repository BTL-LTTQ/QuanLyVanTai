using System.Globalization;
using System.Text.RegularExpressions;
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
        public const string TypePercent = "Giảm giá %";
        public const string TypeFixedAmount = "Giảm giá tiền";
        public const string StatusActive = "Đang áp dụng";
        public const string StatusEnded = "Đã kết thúc";

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");
        private static readonly Regex CodePattern = new("^[A-Z0-9]+$", RegexOptions.Compiled);

        private readonly Func<AppDbContext> _contextFactory;

        public PromotionService() : this(() => new AppDbContext()) { }

        public PromotionService(Func<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        private AppDbContext CreateContext() => _contextFactory();

        public static bool IsFixedAmountType(string? discountType) =>
            !string.IsNullOrWhiteSpace(discountType)
            && (discountType.Contains("tiền", StringComparison.OrdinalIgnoreCase)
                || discountType.Contains("cố định", StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Tự động chuẩn hóa trạng thái khuyến mãi theo ngày kết thúc:
        /// nếu ngày kết thúc đã ở quá khứ (&lt; hôm nay) thì bắt buộc là "Đã kết thúc".
        /// </summary>
        public static string ResolveEffectiveStatus(DateTime endDate, string? requestedStatus, DateTime? referenceToday = null)
        {
            DateTime today = (referenceToday ?? DateTime.Today).Date;
            if (endDate.Date < today)
                return StatusEnded;

            return string.Equals(requestedStatus, StatusEnded, StringComparison.OrdinalIgnoreCase)
                ? StatusEnded
                : StatusActive;
        }

        /// <summary>
        /// Kiểm tra và chuẩn hóa giá trị giảm (dùng chung cho cả UI ErrorProvider và BLL).
        /// • Giảm giá %: chỉ nhận số &gt; 0 và ≤ 100 (hỗ trợ dấu chấm hoặc dấu phẩy thập phân, vd: 10, 10%, 12.5, 12,5).
        /// • Giảm giá tiền: chỉ nhận số nguyên dương (hỗ trợ 50000, 50.000, 50,000, 50.000đ, 50.000 VNĐ).
        /// </summary>
        public static bool TryValidateDiscountValue(
            string? rawValue,
            bool isPercent,
            out decimal parsedValue,
            out string normalizedText,
            out string errorMessage)
        {
            parsedValue = 0m;
            normalizedText = string.Empty;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(rawValue))
            {
                errorMessage = "Vui lòng nhập giá trị khuyến mãi.";
                return false;
            }

            string cleaned = rawValue
                .Replace("%", "", StringComparison.Ordinal)
                .Replace("VNĐ", "", StringComparison.OrdinalIgnoreCase)
                .Replace("VND", "", StringComparison.OrdinalIgnoreCase)
                .Replace("đ", "", StringComparison.OrdinalIgnoreCase)
                .Replace(" ", "", StringComparison.Ordinal)
                .Trim();

            if (string.IsNullOrEmpty(cleaned))
            {
                errorMessage = "Giá trị khuyến mãi phải là số hợp lệ lớn hơn 0.";
                return false;
            }

            if (isPercent)
            {
                // Từ chối định dạng hàng nghìn kiểu số tiền VN (vd: "50.000", "10.000", "50,000") khi đang chọn Giảm giá %
                if (Regex.IsMatch(cleaned, @"^-?\d{1,3}(\.\d{3})+$") || Regex.IsMatch(cleaned, @"^-?\d{1,3}(,\d{3})+$"))
                {
                    errorMessage = "Định dạng giống số tiền (VD: 50.000) — vui lòng nhập % từ 1 đến 100 hoặc đổi loại sang Giảm giá tiền.";
                    return false;
                }

                // Hỗ trợ dấu thập phân "," hoặc "." cho phần trăm (vd: "12,5%" hoặc "12.5%")
                string percentCandidate = cleaned.Replace(',', '.');
                if (!decimal.TryParse(percentCandidate, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture, out parsedValue))
                {
                    errorMessage = "Giá trị giảm (%) phải là số hợp lệ (VD: 10, 15% hoặc 12.5).";
                    return false;
                }

                if (parsedValue <= 0)
                {
                    errorMessage = "Phần trăm giảm phải lớn hơn 0%.";
                    return false;
                }

                if (parsedValue > 100)
                {
                    errorMessage = "Phần trăm giảm không được vượt quá 100%.";
                    return false;
                }

                normalizedText = parsedValue.ToString("0.##", CultureInfo.InvariantCulture) + "%";
                return true;
            }

            // Giảm giá tiền (VNĐ): không cho phép ký tự "%"
            if (rawValue.Contains('%'))
            {
                errorMessage = "Loại giảm theo số tiền không được chứa ký tự '%'.";
                return false;
            }

            // Chuẩn hóa dấu ngăn cách hàng nghìn: "50.000" hoặc "50,000" -> "50000"
            string amountCandidate = cleaned;
            bool hasDot = amountCandidate.Contains('.');
            bool hasComma = amountCandidate.Contains(',');
            if (hasDot && !hasComma && Regex.IsMatch(amountCandidate, @"^-?\d{1,3}(\.\d{3})+$"))
            {
                amountCandidate = amountCandidate.Replace(".", "");
            }
            else if (hasComma && !hasDot && Regex.IsMatch(amountCandidate, @"^-?\d{1,3}(,\d{3})+$"))
            {
                amountCandidate = amountCandidate.Replace(",", "");
            }
            else if (hasDot || hasComma)
            {
                errorMessage = "Số tiền giảm không đúng định dạng (VD: 50000 hoặc 50.000).";
                return false;
            }

            if (!decimal.TryParse(amountCandidate, NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out parsedValue))
            {
                errorMessage = "Số tiền giảm phải là số hợp lệ (VD: 50000 hoặc 50.000).";
                return false;
            }

            if (parsedValue <= 0)
            {
                errorMessage = "Số tiền giảm phải lớn hơn 0 VNĐ.";
                return false;
            }

            if (parsedValue != decimal.Truncate(parsedValue))
            {
                errorMessage = "Số tiền giảm phải là số nguyên VNĐ.";
                return false;
            }

            normalizedText = parsedValue.ToString("N0", ViCulture);
            return true;
        }

        private static (bool IsValid, string Error, string NormalizedCode, string NormalizedType, string NormalizedValue, string EffectiveStatus)
            ValidateAndNormalize(Promotion promotion)
        {
            string code = promotion.Code?.Trim().ToUpperInvariant() ?? string.Empty;
            if (string.IsNullOrEmpty(code))
                return (false, "Vui lòng nhập mã khuyến mãi.", code, "", "", "");

            if (!CodePattern.IsMatch(code))
                return (false, "Mã chỉ gồm chữ không dấu và số (VD: TET2026).", code, "", "", "");

            string name = promotion.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(name))
                return (false, "Vui lòng nhập tên chương trình khuyến mãi.", code, "", "", "");

            bool isFixed = IsFixedAmountType(promotion.DiscountType);
            string normalizedType = isFixed ? TypeFixedAmount : TypePercent;

            if (!TryValidateDiscountValue(promotion.DiscountValue, !isFixed, out _, out string normalizedValue, out string valueErr))
                return (false, valueErr, code, normalizedType, "", "");

            if (promotion.EndDate.Date < promotion.StartDate.Date)
                return (false, "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu.", code, normalizedType, normalizedValue, "");

            string effectiveStatus = ResolveEffectiveStatus(promotion.EndDate, promotion.Status);
            return (true, string.Empty, code, normalizedType, normalizedValue, effectiveStatus);
        }

        public async Task<List<Promotion>> GetPromotionListAsync(string? keyword = null, string? status = null)
        {
            using var db = CreateContext();

            var query = db.Promotions.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.Name.Contains(keyword) || (p.Code != null && p.Code.Contains(keyword)));

            if (!string.IsNullOrWhiteSpace(status) && status != "Tất cả trạng thái")
                query = query.Where(p => p.Status == status);

            return await query.OrderBy(p => p.StartDate).ToListAsync();
        }

        /// <summary>
        /// Đếm số vé chưa bị hủy đang tham chiếu tới mã khuyến mãi này (phục vụ cảnh báo khi sửa/xóa).
        /// </summary>
        public async Task<int> CountActiveTicketsUsingPromotionAsync(string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return 0;

            string cleanCode = code.Trim().ToUpperInvariant();
            using var db = CreateContext();
            return await db.Tickets.AsNoTracking()
                .CountAsync(t => !t.IsDeleted
                                 && t.TicketStatus != "Cancelled"
                                 && t.PromotionCode != null
                                 && t.PromotionCode.ToUpper() == cleanCode);
        }

        public async Task<(bool Success, string Message, Promotion? Created)> CreatePromotionAsync(Promotion promotion)
        {
            var check = ValidateAndNormalize(promotion);
            if (!check.IsValid)
                return (false, check.Error, null);

            using var db = CreateContext();

            bool duplicated = await db.Promotions.AnyAsync(p => p.Code != null && p.Code.ToUpper() == check.NormalizedCode);
            if (duplicated)
                return (false, $"Mã khuyến mãi [{check.NormalizedCode}] đã tồn tại!", null);

            promotion.Code = check.NormalizedCode;
            promotion.Name = promotion.Name.Trim();
            promotion.DiscountType = check.NormalizedType;
            promotion.DiscountValue = check.NormalizedValue;
            promotion.StartDate = promotion.StartDate.Date;
            promotion.EndDate = promotion.EndDate.Date;
            promotion.Status = check.EffectiveStatus;

            db.Promotions.Add(promotion);
            await db.SaveChangesAsync();

            return (true, $"Đã thêm chương trình khuyến mãi [{promotion.Name}]!", promotion);
        }

        public async Task<(bool Success, string Message)> UpdatePromotionAsync(Promotion promotion)
        {
            var check = ValidateAndNormalize(promotion);
            if (!check.IsValid)
                return (false, check.Error);

            using var db = CreateContext();

            var existing = await db.Promotions.FindAsync(promotion.Id);
            if (existing == null)
                return (false, "Không tìm thấy chương trình khuyến mãi cần sửa!");

            bool duplicated = await db.Promotions.AnyAsync(p =>
                p.Code != null && p.Code.ToUpper() == check.NormalizedCode && p.Id != promotion.Id);
            if (duplicated)
                return (false, $"Mã khuyến mãi [{check.NormalizedCode}] đã thuộc chương trình khác!");

            // Bảo toàn lịch sử đối soát: nếu mã cũ đã có vé sử dụng thì không cho đổi mã
            string oldCode = existing.Code?.Trim().ToUpperInvariant() ?? string.Empty;
            if (!string.IsNullOrEmpty(oldCode) && !string.Equals(oldCode, check.NormalizedCode, StringComparison.OrdinalIgnoreCase))
            {
                int usedCount = await db.Tickets.AsNoTracking()
                    .CountAsync(t => !t.IsDeleted
                                     && t.TicketStatus != "Cancelled"
                                     && t.PromotionCode != null
                                     && t.PromotionCode.ToUpper() == oldCode);
                if (usedCount > 0)
                {
                    return (false, $"Mã khuyến mãi [{oldCode}] đã có {usedCount} vé sử dụng, không thể đổi mã để bảo toàn lịch sử giao dịch!");
                }
            }

            existing.Code = check.NormalizedCode;
            existing.Name = promotion.Name.Trim();
            existing.DiscountType = check.NormalizedType;
            existing.DiscountValue = check.NormalizedValue;
            existing.StartDate = promotion.StartDate.Date;
            existing.EndDate = promotion.EndDate.Date;
            existing.Status = check.EffectiveStatus;

            await db.SaveChangesAsync();
            return (true, $"Đã cập nhật khuyến mãi [{existing.Name}]!");
        }

        public async Task<(bool Success, string Message)> DeletePromotionAsync(int promotionId)
        {
            using var db = CreateContext();

            var promotion = await db.Promotions.FindAsync(promotionId);
            if (promotion == null)
                return (false, "Không tìm thấy chương trình khuyến mãi cần xóa!");

            db.Promotions.Remove(promotion); // SaveChanges tự chuyển thành xóa mềm để giữ lịch sử vé
            await db.SaveChangesAsync();

            return (true, $"Đã xóa khuyến mãi [{promotion.Name}]!");
        }
    }
}
