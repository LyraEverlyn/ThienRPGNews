using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Vị trí quảng cáo - mỗi hàng là một chỗ cố định trên giao diện
    /// có thể treo quảng cáo (khung treo).
    /// </summary>
    [Index(nameof(Code), IsUnique = true)]
    public class AdSlot
    {
        #region Primary key
        /// <summary>Mã số vị trí (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Columns
        /// <summary>Mã dùng trong giao diện, ví dụ "header_top" (không trùng).</summary>
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>Tên dễ hiểu cho chủ web, ví dụ "Dưới menu".</summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Ghi chú vị trí này nằm ở đâu.</summary>
        [MaxLength(255)]
        public string? Description { get; set; }

        /// <summary>Kích thước ảnh gợi ý, ví dụ "728x90".</summary>
        [MaxLength(50)]
        public string? RecommendedSize { get; set; }

        /// <summary>Tắt để ẩn cả vị trí. Mặc định bật.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Lúc tạo.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Các quảng cáo treo ở vị trí này (ads.ad_slot_id).</summary>
        public ICollection<Ad> Ads { get; set; } = new List<Ad>();
        #endregion
    }
}
