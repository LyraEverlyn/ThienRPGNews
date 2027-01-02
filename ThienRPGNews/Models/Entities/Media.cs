using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Thư viện ảnh. Lưu thông tin của từng ảnh đã tải lên;
    /// file ảnh nằm trong thư mục của web, bảng chỉ ghi đường dẫn.
    /// </summary>
    [Index(nameof(Path), IsUnique = true)]
    public class Media
    {
        #region Primary key
        /// <summary>Mã ảnh (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Columns
        /// <summary>Đường dẫn tới file ảnh (không trùng).</summary>
        [Required]
        [MaxLength(255)]
        public string Path { get; set; } = string.Empty;

        /// <summary>Tên file lúc tải lên, để dễ tìm lại.</summary>
        [Required]
        [MaxLength(255)]
        public string OriginalName { get; set; } = string.Empty;

        /// <summary>Mô tả ảnh bằng chữ, cho Google và trình đọc màn hình.</summary>
        [MaxLength(255)]
        public string? AltText { get; set; }

        /// <summary>Định dạng, ví dụ "image/webp".</summary>
        [Required]
        [MaxLength(50)]
        public string MimeType { get; set; } = string.Empty;

        /// <summary>Dung lượng (byte), để theo dõi chỗ trống trên hosting.</summary>
        public int SizeBytes { get; set; }

        /// <summary>Chiều rộng theo pixel, giúp trang giữ sẵn chỗ cho ảnh.</summary>
        public short Width { get; set; }

        /// <summary>Chiều cao theo pixel, giúp trang giữ sẵn chỗ cho ảnh.</summary>
        public short Height { get; set; }

        /// <summary>Người tải ảnh lên (users.id).</summary>
        public int? UploadedBy { get; set; }

        /// <summary>Lúc tải lên.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa thông tin gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Người đã tải ảnh lên.</summary>
        [ForeignKey(nameof(UploadedBy))]
        public User? Uploader { get; set; }

        /// <summary>Các danh mục dùng ảnh này làm ảnh đại diện (categories.image_id).</summary>
        public ICollection<Category> Categories { get; set; } = new List<Category>();

        /// <summary>Các bài viết dùng ảnh này làm ảnh đại diện (posts.thumbnail_id).</summary>
        public ICollection<Post> Posts { get; set; } = new List<Post>();

        /// <summary>Các quảng cáo dùng ảnh này làm banner (ads.image_id).</summary>
        public ICollection<Ad> Ads { get; set; } = new List<Ad>();
        #endregion
    }
}
