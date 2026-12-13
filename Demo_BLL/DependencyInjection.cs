using Demo_BLL.Interfaces;
using Demo_BLL.Services;
using Demo_BLL.Services.Auth;
using Demo_BLL.Services.Customers;
using Demo_BLL.Services.Stores;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Demo_BLL;

public static class DependencyInjection
{
    /// <summary>Register every BLL service here (each teammate adds their own lines).</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        // Shared auth
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserAuthService, UserAuthService>();
        services.AddScoped<IStoreLookupService, StoreLookupService>();

        // Customer area (Ahmed)
        services.AddScoped<ICustomerAuthService, CustomerAuthService>();
        services.AddScoped<ICustomerProfileService, CustomerProfileService>();

        // Owner area

        // Shop / cart (Said)
        services.AddScoped<IStorefrontService, StorefrontService>();
        services.AddScoped<ICartService, CartService>();

        // Checkout / admin

        return services;
    }
}
