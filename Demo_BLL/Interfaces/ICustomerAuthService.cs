using Demo_BLL.DTOs.Customers;

namespace Demo_BLL.Interfaces;

public interface ICustomerAuthService
{
    /// <summary>Creates the account (Users) and the store-scoped Customer row, or links a matching guest Customer.</summary>
    Task<CustomerAuthResult> RegisterAsync(Guid tenantId, CustomerRegisterRequest request, CancellationToken ct = default);

    /// <summary>Validates credentials and makes sure the account has a Customer row in this store.</summary>
    Task<CustomerAuthResult> LoginAsync(Guid tenantId, string email, string password, CancellationToken ct = default);

    /// <summary>Read-only: the Customer id of this account in this store, or null.</summary>
    Task<Guid?> GetCustomerIdAsync(Guid tenantId, Guid userId, CancellationToken ct = default);

    /// <summary>Returns the Customer id of this account in this store, creating/linking it when possible (needs a valid phone on the account).</summary>
    Task<Guid?> EnsureCustomerAsync(Guid tenantId, Guid userId, CancellationToken ct = default);
}
