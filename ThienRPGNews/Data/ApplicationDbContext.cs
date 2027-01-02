using Microsoft.EntityFrameworkCore;
using ThienRPGNews.Models.Entities;

namespace ThienRPGNews.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu của web tin tức game.
    /// Khai báo các DbSet và cấu hình quan hệ, quy tắc xóa, chỉ mục tìm kiếm
    /// và lọc thùng rác (soft delete) bằng Fluent API.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        #region Constructor
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        #endregion

        #region DbSets
        /// <summary>Tài khoản quản trị (đăng nhập bằng Google).</summary>
        public DbSet<User> Users => Set<User>();

        /// <summary>Danh mục 2 cấp.</summary>
        public DbSet<Category> Categories => Set<Category>();

        /// <summary>Bài viết.</summary>
        public DbSet<Post> Posts => Set<Post>();

        /// <summary>Thẻ.</summary>
        public DbSet<Tag> Tags => Set<Tag>();

        /// <summary>Bảng nối bài viết - thẻ.</summary>
        public DbSet<PostTag> PostTags => Set<PostTag>();

        /// <summary>Thư viện ảnh.</summary>
        public DbSet<Media> Media => Set<Media>();

        /// <summary>Vị trí quảng cáo.</summary>
        public DbSet<AdSlot> AdSlots => Set<AdSlot>();

        /// <summary>Quảng cáo.</summary>
        public DbSet<Ad> Ads => Set<Ad>();

        /// <summary>Lượt bấm banner theo ngày.</summary>
        public DbSet<AdClickDaily> AdClicksDaily => Set<AdClickDaily>();

        /// <summary>Lượt xem bài theo ngày.</summary>
        public DbSet<PageViewDaily> PageViewsDaily => Set<PageViewDaily>();

        /// <summary>Cài đặt chung.</summary>
        public DbSet<Setting> Settings => Set<Setting>();
        #endregion

        #region Model configuration
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureUser(modelBuilder);
            ConfigureCategory(modelBuilder);
            ConfigurePost(modelBuilder);
            ConfigureTag(modelBuilder);
            ConfigureMedia(modelBuilder);
            ConfigureAdSlot(modelBuilder);
            ConfigureAd(modelBuilder);
        }

        /// <summary>Quan hệ xuất phát từ User.</summary>
        private static void ConfigureUser(ModelBuilder modelBuilder)
        {
            // users -> posts (author_id): CHẶN xóa. Khóa tài khoản thay vì xóa.
            modelBuilder.Entity<User>()
                .HasMany(u => u.AuthoredPosts)
                .WithOne(p => p.Author)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // users -> media (uploaded_by): giữ ảnh, để trống người tải.
            modelBuilder.Entity<User>()
                .HasMany(u => u.UploadedMedia)
                .WithOne(m => m.Uploader)
                .HasForeignKey(m => m.UploadedBy)
                .OnDelete(DeleteBehavior.SetNull);
        }

        /// <summary>Quan hệ xuất phát từ Category.</summary>
        private static void ConfigureCategory(ModelBuilder modelBuilder)
        {
            // categories -> categories (parent_id): CHẶN nếu còn danh mục con.
            modelBuilder.Entity<Category>()
                .HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // categories -> posts (category_id): CHẶN nếu còn bài (kể cả trong thùng rác).
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Posts)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // media -> categories (image_id): giữ danh mục, để trống ảnh.
            modelBuilder.Entity<Category>()
                .HasOne(c => c.Image)
                .WithMany(m => m.Categories)
                .HasForeignKey(c => c.ImageId)
                .OnDelete(DeleteBehavior.SetNull);
        }

        /// <summary>Quan hệ, chỉ mục tìm kiếm và lọc thùng rác của Post.</summary>
        private static void ConfigurePost(ModelBuilder modelBuilder)
        {
            // media -> posts (thumbnail_id): giữ bài, để trống ảnh đại diện.
            modelBuilder.Entity<Post>()
                .HasOne(p => p.Thumbnail)
                .WithMany(m => m.Posts)
                .HasForeignKey(p => p.ThumbnailId)
                .OnDelete(DeleteBehavior.SetNull);

            // posts -> post_tag (post_id): xóa bài thì xóa liên kết thẻ theo.
            modelBuilder.Entity<Post>()
                .HasMany(p => p.PostTags)
                .WithOne(pt => pt.Post)
                .HasForeignKey(pt => pt.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // posts -> page_views_daily (post_id): xóa bài thì xóa số liệu theo.
            modelBuilder.Entity<Post>()
                .HasMany(p => p.PageViews)
                .WithOne(pv => pv.Post)
                .HasForeignKey(pv => pv.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // Chỉ mục FULLTEXT phục vụ ô tìm kiếm (chỉ chạy trên MySQL).
            modelBuilder.Entity<Post>()
                .HasIndex(p => new { p.Title, p.Excerpt })
                .IsFullText();

            // Thùng rác: mặc định chỉ lấy bài chưa bị xóa mềm.
            modelBuilder.Entity<Post>()
                .HasQueryFilter(p => p.DeletedAt == null);
        }

        /// <summary>Quan hệ xuất phát từ Tag.</summary>
        private static void ConfigureTag(ModelBuilder modelBuilder)
        {
            // tags -> post_tag (tag_id): xóa thẻ thì xóa liên kết theo, bài viết vẫn còn.
            modelBuilder.Entity<Tag>()
                .HasMany(t => t.PostTags)
                .WithOne(pt => pt.Tag)
                .HasForeignKey(pt => pt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        /// <summary>Quan hệ xuất phát từ Media.</summary>
        private static void ConfigureMedia(ModelBuilder modelBuilder)
        {
            // media -> ads (image_id): CHẶN nếu banner còn dùng ảnh.
            modelBuilder.Entity<Media>()
                .HasMany(m => m.Ads)
                .WithOne(a => a.Image)
                .HasForeignKey(a => a.ImageId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        /// <summary>Quan hệ xuất phát từ AdSlot.</summary>
        private static void ConfigureAdSlot(ModelBuilder modelBuilder)
        {
            // ad_slots -> ads (ad_slot_id): CHẶN nếu còn quảng cáo.
            modelBuilder.Entity<AdSlot>()
                .HasMany(s => s.Ads)
                .WithOne(a => a.AdSlot)
                .HasForeignKey(a => a.AdSlotId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        /// <summary>Quan hệ xuất phát từ Ad.</summary>
        private static void ConfigureAd(ModelBuilder modelBuilder)
        {
            // ads -> ad_clicks_daily (ad_id): CHẶN để giữ số liệu. Tắt quảng cáo thay vì xóa.
            modelBuilder.Entity<Ad>()
                .HasMany(a => a.ClicksDaily)
                .WithOne(c => c.Ad)
                .HasForeignKey(c => c.AdId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        #endregion
    }
}
