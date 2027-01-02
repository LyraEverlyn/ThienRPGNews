using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Bảng nối nhiều-nhiều giữa bài viết và thẻ (post_tag).
    /// Mỗi hàng nghĩa là "bài này gắn thẻ này".
    /// Khóa chính gồm cả hai cột nên một thẻ không thể gắn hai lần vào cùng một bài.
    /// </summary>
    [PrimaryKey(nameof(PostId), nameof(TagId))]
    public class PostTag
    {
        #region Composite primary key / foreign keys
        /// <summary>Bài viết (posts.id).</summary>
        public int PostId { get; set; }

        /// <summary>Thẻ được gắn (tags.id).</summary>
        public int TagId { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Bài viết được gắn thẻ.</summary>
        [ForeignKey(nameof(PostId))]
        public Post? Post { get; set; }

        /// <summary>Thẻ được gắn vào bài.</summary>
        [ForeignKey(nameof(TagId))]
        public Tag? Tag { get; set; }
        #endregion
    }
}
