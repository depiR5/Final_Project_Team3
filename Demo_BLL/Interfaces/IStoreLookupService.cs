using Demo_BLL.DTOs.Stores;

namespace Demo_BLL.Interfaces;

/// <summary>
/// Resolves a store from its URL slug. Only stores that are Active AND published are visible to customers.
/// Temporary home: the shop-front owner can take this over or extend it.
/// </summary>
public interface IStoreLookupService
{
    Task<StoreInfo?> GetActiveStoreAsync(string slug, CancellationToken ct = default);
}
