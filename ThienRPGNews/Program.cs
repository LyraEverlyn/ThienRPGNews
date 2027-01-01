using CloudinaryDotNet;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Threading.RateLimiting;
using ThienRPGNews.Data;
using ThienRPGNews.Repositories.Implementations;
using ThienRPGNews.Repositories.Interfaces;
using ThienRPGNews.Services.FileStorage;

namespace ThienRPGNews
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            DotNetEnv.Env.TraversePath().Load();

            var builder = WebApplication.CreateBuilder(args);

            // Data Services
            AddDataStores(builder.Services, builder.Configuration);
            AddMediaStorage(builder.Services, builder.Configuration);

            // Functional Services
            AddCoreServices(builder.Services);


            builder.Services.AddControllersWithViews();

            // Other Services
            AddRateLimits(builder.Services);

            var app = builder.Build();
            app.Logger.LogInformation("Application Environment: {Env}", app.Environment.EnvironmentName);

            MigrateDatabase(app);
            ConfigurePipeline(app);
            app.Run();
        }

        private static void AddCoreServices(IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            //services.AddScoped<IUserRepository, UserRepository>();
        }


        private static void AddDataStores(IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DatabaseConnection")
                                   ?? throw new InvalidOperationException("Database connection string is missing.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(
                    connectionString,
                    new MySqlServerVersion(new Version(8, 0, 0)),
                    mysqlOptions => mysqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null)));

            var redisConnectionString = config.GetConnectionString("RedisConnection")
                                        ?? throw new InvalidOperationException("Redis connection string is missing.");
            var redisOptions = ConfigurationOptions.Parse(redisConnectionString);
            redisOptions.AbortOnConnectFail = false;

            services.AddStackExchangeRedisCache(options =>
            {
                options.ConfigurationOptions = redisOptions;
                options.InstanceName = "ThienRPGNews_";
            });
            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisOptions));
        }

        private static void MigrateDatabase(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
        }

        private static void AddMediaStorage(IServiceCollection services, IConfiguration config)
        {
            var settings = config.GetSection("CloudinarySettings");
            string cloudName = settings["CloudName"] ?? throw new InvalidOperationException("Cloudinary CloudName is missing.");
            string apiKey = settings["ApiKey"] ?? throw new InvalidOperationException("Cloudinary ApiKey is missing.");
            string apiSecret = settings["ApiSecret"] ?? throw new InvalidOperationException("Cloudinary ApiSecret is missing.");

            services.AddSingleton(new Cloudinary(new Account(cloudName, apiKey, apiSecret)));
            services.AddScoped<IFileStorageService, CloudinaryStorageService>();
        }

        
        private static void AddRateLimits(IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                // TODO: Customize rate limiting rules based on your application's needs.
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    });
                });

                options.OnRejected = async (context, cancellationToken) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    await context.HttpContext.Response.WriteAsync("Too many requests. Please try again later.", cancellationToken);
                };
            });
        }

        private static void ConfigurePipeline(WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthorization();
            app.UseAuthentication();
            app.UseRateLimiter();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
        }
    }
}
