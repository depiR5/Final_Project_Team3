using Demo_BLL;
using OnlineDemo_PL.Routing;
using OnlineDemo_PL.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace OnlineDemo_PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            // قيد الـ slug: يمنع إن /Home أو /css وغيرهم يتفسّروا كأنهم متاجر
            builder.Services.Configure<RouteOptions>(o => o.ConstraintMap["storeSlug"] = typeof(StoreSlugRouteConstraint));
            builder.Services.AddDbContext<Demo_DAL.Contexts.AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddBusinessLogic();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentCustomerService, CurrentCustomerService>();

            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "Localy.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                        ? CookieSecurePolicy.SameAsRequest
                        : CookieSecurePolicy.Always;
                    options.ExpireTimeSpan = TimeSpan.FromDays(14);
                    options.SlidingExpiration = true;
                    // Placeholders: the customer flow (step 4) redirects to the store-scoped login instead.
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    // Inside a store URL ("/{slug}/...") send the user to that store's login page.
                    options.Events.OnRedirectToLogin = ctx =>
                    {
                        var slug = ctx.Request.RouteValues["slug"] as string;
                        var target = string.IsNullOrEmpty(slug) ? options.LoginPath.Value : $"/{slug}/account/login";
                        var returnUrl = Uri.EscapeDataString(ctx.Request.PathBase + ctx.Request.Path + ctx.Request.QueryString);
                        ctx.Response.Redirect($"{target}?returnUrl={returnUrl}");
                        return Task.CompletedTask;
                    };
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
            app.UseRouting();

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
