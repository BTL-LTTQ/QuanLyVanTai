using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyVanTai.DAL.Models
{
    [Table("NotificationHistories")]
    public class NotificationHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Channel { get; set; } = "Email"; // Email, SMS

        [Required]
        [MaxLength(150)]
        public string Recipient { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Subject { get; set; }

        [MaxLength(1000)]
        public string? ContentSummary { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Success"; // Success, Failed

        [MaxLength(500)]
        public string? ErrorMessage { get; set; }

        [MaxLength(50)]
        public string? Provider { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
