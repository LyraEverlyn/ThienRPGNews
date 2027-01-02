using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Thẻ - nhãn tự do như "code", "hướng dẫn",
    /// dùng để gom bài cùng chủ đề giữa nhiều game.
    /// </summary>
    [Index(nameof(Name), IsUnique = true)]
    [Index(nameof(Slug), IsUnique = true)]
    public class Tag
    {
        #region Primary key
        /// <summary>Mã thẻ (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Columns
        /// <summary>Tên thẻ hiển thị (không trùng).</summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Tên không dấu trên địa chỉ web (không trùng).</summary>
        [Required]
        [MaxLength(60)]
        public string Slug { get; set; } = string.Empty;

        /// <summary>Lúc tạo.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Liên kết tới các bài viết qua bảng nối post_tag.</summary>
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
        #endregion
    }
}
