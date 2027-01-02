using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ThienRPGNews.Models.Entities
{
    /// <summary>
    /// Quảng cáo - mỗi hàng là một banner ảnh hoặc một đoạn mã nhúng,
    /// treo ở đúng một vị trí (ad_slots).
    /// </summary>
    [Index(nameof(AdSlotId), nameof(IsActive))]
    public class Ad
    {
        #region Primary key
        /// <summary>Mã quảng cáo (khóa chính, tự tăng).</summary>
        public int Id { get; set; }
        #endregion

        #region Foreign keys
        /// <summary>Vị trí treo quảng cáo (ad_slots.id).</summary>
        public int AdSlotId { get; set; }

        /// <summary>Ảnh banner (media.id). Bắt buộc khi Type là "image".</summary>
        public int? ImageId { get; set; }
        #endregion

        #region Columns
        /// <summary>Tên gọi nội bộ, độc giả không thấy.</summary>
        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        /// <summary>Nhãn hàng thuê chỗ. Trống nếu là mạng quảng cáo.</summary>
        [MaxLength(255)]
        public string? AdvertiserName { get; set; }

        /// <summary>Loại: "image" (banner ảnh) hoặc "html" (mã nhúng như AdSense).</summary>
        [Required]
        [MaxLength(20)]
        public string Type { get; set; } = string.Empty;

        /// <summary>Trang mở ra khi bấm banner. Bắt buộc khi Type là "image".</summary>
        [MaxLength(2048)]
        public string? LinkUrl { get; set; }

        /// <summary>Đoạn mã nhúng. Bắt buộc khi Type là "html".</summary>
        [Column(TypeName = "text")]
        public string? HtmlCode { get; set; }

        /// <summary>Bắt đầu chạy. Trống là chạy ngay.</summary>
        public DateTime? StartAt { get; set; }

        /// <summary>Ngừng chạy. Trống là không giới hạn.</summary>
        public DateTime? EndAt { get; set; }

        /// <summary>Độ ưu tiên, số lớn được chọn trước. Mặc định 0.</summary>
        public short Priority { get; set; } = 0;

        /// <summary>Tắt để tạm ngừng. Mặc định bật.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Lúc tạo.</summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>Lúc sửa gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
        #endregion

        #region Navigation properties
        /// <summary>Vị trí treo quảng cáo.</summary>
        [ForeignKey(nameof(AdSlotId))]
        public AdSlot? AdSlot { get; set; }

        /// <summary>Ảnh banner.</summary>
        [ForeignKey(nameof(ImageId))]
        public Media? Image { get; set; }

        /// <summary>Thống kê lượt bấm theo ngày.</summary>
        public ICollection<AdClickDaily> ClicksDaily { get; set; } = new List<AdClickDaily>();
        #endregion
    }
}
