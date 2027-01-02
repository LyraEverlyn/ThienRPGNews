using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Cài đặt chung của web. Mỗi hàng là một cài đặt (dạng khóa - giá trị);
    /// thêm cài đặt mới chỉ là thêm một hàng, không phải sửa cấu trúc bảng.
    /// </summary>
    public class Setting
    {
        #region Primary key
        /// <summary>Tên cài đặt, ví dụ "site_name", "ads_txt" (khóa chính).</summary>
        [Key]
        [MaxLength(100)]
        public string Key { get; set; } = string.Empty;
        #endregion

        #region Columns
        /// <summary>Giá trị của cài đặt.</summary>
        [Column(TypeName = "text")]
        public string? Value { get; set; }

        /// <summary>Nhóm hiển thị trong trang quản trị: chung, mạng xã hội, quảng cáo. Mặc định "general".</summary>
        [Required]
        [MaxLength(50)]
        public string Group { get; set; } = "general";

        /// <summary>Lúc tạo.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion
    }
}
