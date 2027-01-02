using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Bài viết - bảng trung tâm của hệ thống. Mỗi hàng là một bài.
    /// Hỗ trợ thùng rác (soft delete) qua cột DeletedAt.
    /// </summary>
    [Index(nameof(Slug), IsUnique = true)]
    [Index(nameof(Status), nameof(PublishedAt))]
    [Index(nameof(CategoryId), nameof(Status), nameof(PublishedAt))]
    public class Post
    {
        #region Primary key
        /// <summary>Mã bài viết (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Foreign keys
        /// <summary>Danh mục chứa bài, cấp 1 hoặc cấp 2 (categories.id).</summary>
        public int CategoryId { get; set; }

        /// <summary>Người viết bài (users.id).</summary>
        public int AuthorId { get; set; }

        /// <summary>Ảnh đại diện, hiện ở danh sách bài và khi chia sẻ (media.id).</summary>
        public int? ThumbnailId { get; set; }
        #endregion

        #region Columns
        /// <summary>Tiêu đề bài.</summary>
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        /// <summary>Tiêu đề không dấu trên địa chỉ web, sinh từ Title (không trùng).</summary>
        [Required]
        [MaxLength(255)]
        public string Slug { get; set; } = string.Empty;

        /// <summary>Tóm tắt ngắn. Trống thì lấy đoạn đầu của bài.</summary>
        [MaxLength(500)]
        public string? Excerpt { get; set; }

        /// <summary>Nội dung bài kèm định dạng và ảnh. Nháp có thể trống; khi đăng thì bắt buộc.</summary>
        [Column(TypeName = "longtext")]
        public string? Content { get; set; }

        /// <summary>Trạng thái: "draft" (nháp), "scheduled" (hẹn giờ), "published" (đã đăng). Mặc định "draft".</summary>
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "draft";

        /// <summary>Thời điểm đăng, hoặc giờ hẹn đăng. Bắt buộc khi hẹn giờ.</summary>
        public DateTime? PublishedAt { get; set; }

        /// <summary>Bật để đưa bài lên khu nổi bật ở trang chủ. Mặc định tắt.</summary>
        public bool IsFeatured { get; set; } = false;

        /// <summary>Tổng lượt xem từ trước đến nay. Mặc định 0.</summary>
        public int ViewCount { get; set; } = 0;

        /// <summary>Tiêu đề trên Google. Trống thì dùng Title.</summary>
        [MaxLength(255)]
        public string? MetaTitle { get; set; }

        /// <summary>Mô tả trên Google. Trống thì dùng Excerpt.</summary>
        [MaxLength(255)]
        public string? MetaDescription { get; set; }

        /// <summary>Lúc tạo.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>Có giá trị nghĩa là bài đang trong thùng rác, vẫn khôi phục được.</summary>
        public DateTime? DeletedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Danh mục chứa bài.</summary>
        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        /// <summary>Tác giả bài viết.</summary>
        [ForeignKey(nameof(AuthorId))]
        public User? Author { get; set; }

        /// <summary>Ảnh đại diện.</summary>
        [ForeignKey(nameof(ThumbnailId))]
        public Media? Thumbnail { get; set; }

        /// <summary>Liên kết tới các thẻ qua bảng nối post_tag.</summary>
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();

        /// <summary>Thống kê lượt xem theo ngày.</summary>
        public ICollection<PageViewDaily> PageViews { get; set; } = new List<PageViewDaily>();
        #endregion
    }
}
