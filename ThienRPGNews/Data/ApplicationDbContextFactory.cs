using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ThienRPGNews.Data
{
    /// <summary>
    /// Factory tạo ApplicationDbContext lúc THIẾT KẾ (design-time), phục vụ EF Core Tools
    /// khi chạy Add-Migration / Update-Database trong Package Manager Console của Visual Studio.
    /// Nhờ factory này, việc tạo migration KHÔNG cần khởi động toàn bộ ứng dụng
    /// (không cần Redis hay Cloudinary như lúc chạy thật), chỉ cần chuỗi kết nối MySQL.
    /// </summary>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        #region IDesignTimeDbContextFactory
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // Nạp biến môi trường từ file .env (nếu có) để lấy chuỗi kết nối.
            DotNetEnv.Env.TraversePath().Load();

            // Migration không cần kết nối DB thật; chỉ cần provider + phiên bản server.
            // Nếu thiếu biến môi trường, dùng tạm một chuỗi mặc định để vẫn sinh được migration.
            var connectionString =
                Environment.GetEnvironmentVariable("ConnectionStrings__DatabaseConnection")
                ?? "Server=localhost;Port=3306;Database=thienrpg_news;User=root;Password=;";

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 0)));

            return new ApplicationDbContext(optionsBuilder.Options);
        }
        #endregion
    }
}
