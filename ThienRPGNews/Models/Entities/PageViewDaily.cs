using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Lượt xem bài theo ngày. Mỗi hàng là lượt xem của một bài trong một ngày,
    /// phục vụ mục "xem nhiều tuần này" và biểu đồ 7 ngày ở trang quản trị.
    /// </summary>
    [PrimaryKey(nameof(PostId), nameof(Date))]
    [Index(nameof(Date))]
    public class PageViewDaily
    {
        #region Composite primary key / foreign keys
        /// <summary>Bài được xem (posts.id).</summary>
        public int PostId { get; set; }

        /// <summary>Ngày ghi nhận (có chỉ mục riêng).</summary>
        [Column(TypeName = "date")]
        public DateOnly Date { get; set; }
        #endregion

        #region Columns
        /// <summary>Số lượt xem trong ngày. Mặc định 0.</summary>
        public int Views { get; set; } = 0;
        #endregion

        #region Navigation properties
        /// <summary>Bài viết được ghi nhận lượt xem.</summary>
        [ForeignKey(nameof(PostId))]
        public Post? Post { get; set; }
        #endregion
    }
}
