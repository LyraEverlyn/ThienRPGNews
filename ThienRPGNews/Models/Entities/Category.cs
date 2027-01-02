using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Danh mục 2 cấp, lưu chung trong một bảng.
    /// ParentId để trống là danh mục cấp 1 (ví dụ "Roblox"),
    /// có giá trị là danh mục cấp 2 (ví dụ "Blox Fruits").
    /// </summary>
    [Index(nameof(Slug), IsUnique = true)]
    public class Category
    {
        #region Primary key
        /// <summary>Mã danh mục (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Columns
        /// <summary>Mã danh mục cha (categories.parent_id). Trống nếu là cấp 1.</summary>
        public int? ParentId { get; set; }

        /// <summary>Tên hiển thị, ví dụ "Blox Fruits".</summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Tên không dấu trên địa chỉ web, ví dụ "blox-fruits" (không trùng).</summary>
        [Required]
        [MaxLength(120)]
        public string Slug { get; set; } = string.Empty;

        /// <summary>Đoạn giới thiệu đầu trang danh mục.</summary>
        [Column(TypeName = "text")]
        public string? Description { get; set; }

        /// <summary>Ảnh đại diện của danh mục (media.id).</summary>
        public int? ImageId { get; set; }

        /// <summary>Thứ tự trên menu, số nhỏ đứng trước. Mặc định 0.</summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>Tắt để ẩn danh mục khỏi web. Mặc định bật.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Tiêu đề trên Google. Trống thì dùng Name.</summary>
        [MaxLength(255)]
        public string? MetaTitle { get; set; }

        /// <summary>Mô tả trên Google. Trống thì dùng Description rút gọn.</summary>
        [MaxLength(255)]
        public string? MetaDescription { get; set; }

        /// <summary>Lúc tạo.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Danh mục cha (tự tham chiếu qua ParentId).</summary>
        [ForeignKey(nameof(ParentId))]
        public Category? Parent { get; set; }

        /// <summary>Các danh mục con cấp 2.</summary>
        public ICollection<Category> Children { get; set; } = new List<Category>();

        /// <summary>Ảnh đại diện của danh mục.</summary>
        [ForeignKey(nameof(ImageId))]
        public Media? Image { get; set; }

        /// <summary>Các bài viết thuộc danh mục này (posts.category_id).</summary>
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        #endregion
    }
}
