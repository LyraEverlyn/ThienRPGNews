using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Tài khoản quản trị (admin/editor). Độc giả không cần tài khoản.
    /// Web chỉ đăng nhập bằng Google (không dùng mật khẩu), nên tài khoản
    /// được định danh qua GoogleId. Tên hiển thị dùng làm tên tác giả dưới bài.
    /// </summary>
    [Index(nameof(GoogleId), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        #region Primary key
        /// <summary>Mã tài khoản (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Columns
        /// <summary>
        /// Định danh tài khoản Google (trường "sub" trong hồ sơ Google OpenID),
        /// dùng để nhận diện khi đăng nhập (không trùng).
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string GoogleId { get; set; } = string.Empty;

        /// <summary>Email lấy từ tài khoản Google (không trùng).</summary>
        [Required]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        /// <summary>Tên hiển thị, dùng làm tên tác giả dưới bài.</summary>
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Ảnh đại diện lấy từ Google (URL). Có thể trống.</summary>
        [MaxLength(2048)]
        public string? AvatarUrl { get; set; }

        /// <summary>Vai trò: "admin" hoặc "editor". Mặc định "editor".</summary>
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "editor";

        /// <summary>Tắt để khóa tài khoản mà vẫn giữ bài đã viết. Mặc định bật.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Lần đăng nhập gần nhất, giúp phát hiện truy cập lạ.</summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>Lúc tạo tài khoản.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Các bài viết do người này làm tác giả (posts.author_id).</summary>
        public ICollection<Post> AuthoredPosts { get; set; } = new List<Post>();

        /// <summary>Các ảnh do người này tải lên (media.uploaded_by).</summary>
        public ICollection<Media> UploadedMedia { get; set; } = new List<Media>();
        #endregion
    }
}
