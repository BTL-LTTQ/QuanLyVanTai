using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Interfaces;

namespace QuanLyVanTai.DAL.Models
{
    [Table("Promotions")]
    public class Promotion : ISoftDelete, IAuditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [MaxLength(30)]
        public string? Code { get; set; } // Mã nhập khi đặt vé, VD: TET2026 (duy nhất, không phân biệt hoa thường)

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty; // Tên chương trình khuyến mãi

        [Required]
        [MaxLength(30)]
        public string DiscountType { get; set; } = "Giảm giá %"; // Giảm giá % / Giảm giá tiền

        [Required]
        [MaxLength(30)]
        public string DiscountValue { get; set; } = string.Empty; // VD: 20% hoặc 50.000

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public decimal? MaxDiscount { get; set; } // Giảm tối đa (VNĐ), chỉ áp dụng cho loại giảm %
        public decimal? MinSubTotal { get; set; } // Đơn tối thiểu (VNĐ) mới được áp dụng mã

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Đang áp dụng"; // Đang áp dụng / Đã kết thúc

        // Tracking / Auditing
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [MaxLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        [MaxLength(50)]
        public string? UpdatedBy { get; set; }

        // Soft Delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        [MaxLength(50)]
        public string? DeletedBy { get; set; }
    }
}
