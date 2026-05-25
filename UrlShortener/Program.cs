using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Configurations;
using UrlShortener.Infrastructure.Data;
using UrlShortener.Infrastructure.Identity;
using UrlShortener.Infrastructure.Repositories;
using UrlShortener.Infrastructure.Services.Implementations;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            AppConfig appConfig = new AppConfig();
            builder.Configuration.GetSection("Project").Bind(appConfig);

            builder.Services.AddSingleton(appConfig);

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                appConfig.Database.ConnectionStrings.DefaultConnection));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;
            }).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/AccessDenied";

                options.Cookie.HttpOnly = true;
                options.Cookie.Name = "ShortUrl.Auth";
                
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });

            builder.Services.AddScoped<IShortUrlRepository, ShortUrlRepository>();
            builder.Services.AddScoped<IUrlClickRepository, UrlClickRepository>();
            builder.Services.AddScoped<IDataManager, DataManager>();
            builder.Services.AddScoped<IShortcutGeneratorService, ShortcutGeneratorService>();
            builder.Services.AddScoped<IShortUrlCreationService, ShortUrlCreationService>();
            builder.Services.AddScoped<IPasswordHasher<ShortUrl>, PasswordHasher<ShortUrl>>();
            builder.Services.AddScoped<IShortUrlPasswordService, ShortUrlPasswordService>();
            builder.Services.AddScoped<IUrlClickService, UrlClickService>();
            builder.Services.AddScoped<IShortUrlStatisticsService, ShortUrlStatisticsService>();

            builder.Services.Configure<RouteOptions>(options =>
            {
                options.LowercaseUrls = true;
                options.LowercaseQueryStrings = true;
            });

            builder.Services.AddControllersWithViews();

            WebApplication app = builder.Build();

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
            app.MapControllerRoute(
                name: "shorturls",
                pattern: "{shortcut}",
                defaults: new { controller = "Urls", action = "RedirectToOriginal" });

            await app.RunAsync();
        }
    }
}
