using Demo_BLL.Interfaces;
using Demo_BLL.Repositories;
using Demo_BLL.Services;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Demo_BLL
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>Registers the business-layer services and repositories. Call once from the presentation layer.</summary>
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
        {
            services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IOwnerAccountService, OwnerAccountService>();
            services.AddScoped<IStoreRepository, StoreRepository>();
            services.AddScoped<IStoreService, StoreService>();
            return services;
        }
    }
}
