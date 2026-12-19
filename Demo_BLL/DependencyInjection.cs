using Demo_BLL.Interfaces;
using Demo_BLL.Services;
using Demo_BLL.Services.Auth;
using Demo_BLL.Services.Customers;
using Demo_BLL.Services.Stores;
using Demo_BLL.Repositories;
using Demo_BLL.Services;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Demo_BLL;

public static class DependencyInjection
{
    /// <summary>Register every BLL service here (each teammate adds their own lines).</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        // Shared authentication and persistence services
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserAuthService, UserAuthService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IStoreLookupService, StoreLookupService>();

        // Owner account and store onboarding/dashboard services
        services.AddScoped<IOwnerAccountService, OwnerAccountService>();
        services.AddScoped<IStoreService, StoreService>();

        // Customer area (Ahmed)
        services.AddScoped<ICustomerAuthService, CustomerAuthService>();
        services.AddScoped<ICustomerProfileService, CustomerProfileService>();
        services.AddScoped<ICustomerAddressService, CustomerAddressService>();
        services.AddScoped<ICheckoutCustomerService, CheckoutCustomerService>();
        services.AddScoped<ICustomerOrdersService, CustomerOrdersService>();

        // Owner area

        // Shop / cart (Said)
        services.AddScoped<IStorefrontService, StorefrontService>();
        services.AddScoped<ICartService, CartService>();

        // Checkout / admin

        return services;
    }
}
