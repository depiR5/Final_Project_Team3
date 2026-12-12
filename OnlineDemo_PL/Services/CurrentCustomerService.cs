using Demo_BLL.Interfaces;
using OnlineDemo_PL.Security;

namespace OnlineDemo_PL.Services;

public interface ICurrentCustomerService
{
    /// <summary>
    /// The Customer id of the signed-in account in the store of the current request ("{slug}" route value).
    /// Null for guests, outside a store URL, or if the account has no Customer row in this store yet.
    /// </summary>
    Task<Guid?> GetCustomerIdAsync(CancellationToken ct = default);
}

public sealed class CurrentCustomerService : ICurrentCustomerService
{
    private readonly IHttpContextAccessor _http;
    private readonly IStoreLookupService _stores;
    private readonly ICustomerAuthService _customers;

    public CurrentCustomerService(IHttpContextAccessor http, IStoreLookupService stores, ICustomerAuthService customers)
    {
        _http = http;
        _stores = stores;
        _customers = customers;
    }

    public async Task<Guid?> GetCustomerIdAsync(CancellationToken ct = default)
    {
        var ctx = _http.HttpContext;
        var userId = ctx?.User.GetUserId();
        var slug = ctx?.Request.RouteValues["slug"] as string;
        if (userId is null || string.IsNullOrEmpty(slug))
            return null;

        var store = await _stores.GetActiveStoreAsync(slug, ct);
        return store is null ? null : await _customers.GetCustomerIdAsync(store.Id, userId.Value, ct);
    }
}
