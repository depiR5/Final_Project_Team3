using System.Threading.RateLimiting;
using Demo_BLL;

using OnlineDemo_PL.Routing;
using OnlineDemo_PL.Services;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineDemo_PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            
            // قيد الـ slug: يمنع إن /Home أو /css وغيرهم يتفسّروا كأنهم متاجر
            builder.Services.Configure<RouteOptions>(o => o.ConstraintMap["storeSlug"] = typeof(StoreSlugRouteConstraint));

            builder.Services.AddControllersWithViews(options =>
            {
                // CSRF protection for every unsafe request (POST/PUT/DELETE) by default.
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            builder.Services.AddDbContext<Demo_DAL.Contexts.AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Also registers IPasswordHasher<User>, used by owner accounts and Platform Admin sign-in.
            builder.Services.AddBusinessLogic();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentCustomerService, CurrentCustomerService>();

            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/owner/sign-in";
                    options.AccessDeniedPath = "/owner/access-denied";
                    options.Cookie.Name = ".Localy.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    // Secure-only in production; SameAsRequest keeps the plain-http dev profile usable.
                    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                        ? CookieSecurePolicy.SameAsRequest
                        : CookieSecurePolicy.Always;
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });
            builder.Services.AddAuthorization();

            // Slows down brute-force attempts against sign-in / sign-up (per client IP).
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("auth", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));

                // Live "is this store link available?" checks while typing.
                options.AddPolicy("slug-check", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 60,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            // السلة: /{slug}/cart/{action}  (لازم تيجي قبل route المتجر)
            app.MapControllerRoute(
                name: "store-cart",
                pattern: "{slug:storeSlug}/cart/{action=Index}",
                defaults: new { controller = "Cart" })
                .WithStaticAssets();

            // المتجر: /{slug} و/{slug}/catalog و/{slug}/product/{id}
            // (مسارات الحساب {slug}/account/... بتاعة أحمد attribute routes ومش بتتعارض لأن مفيش action بالاسم ده هنا)
            app.MapControllerRoute(
                name: "store",
                pattern: "{slug:storeSlug}/{action=Index}/{id?}",
                defaults: new { controller = "Store" })
                .WithStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
