using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Lượt bấm banner theo ngày. Mỗi hàng là số lượt bấm của một banner
    /// trong một ngày, dùng làm báo cáo cho nhãn hàng.
    /// </summary>
    [PrimaryKey(nameof(AdId), nameof(Date))]
    public class AdClickDaily
    {
        #region Composite primary key / foreign keys
        /// <summary>Banner được bấm (ads.id).</summary>
        public int AdId { get; set; }

        /// <summary>Ngày ghi nhận.</summary>
        [Column(TypeName = "date")]
        public DateOnly Date { get; set; }
        #endregion

        #region Columns
        /// <summary>Số lượt bấm trong ngày. Mặc định 0.</summary>
        public int Clicks { get; set; } = 0;
        #endregion

        #region Navigation properties
        /// <summary>Quảng cáo được ghi nhận lượt bấm.</summary>
        [ForeignKey(nameof(AdId))]
        public Ad? Ad { get; set; }
        #endregion
    }
}
