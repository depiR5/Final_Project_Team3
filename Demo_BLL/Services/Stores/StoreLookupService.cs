using Demo_BLL.DTOs.Stores;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Stores;

internal sealed class StoreLookupService : IStoreLookupService
{
    private readonly AppDbContext _db;

    public StoreLookupService(AppDbContext db) => _db = db;

    public async Task<StoreInfo?> GetActiveStoreAsync(string slug, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return null;

        var normalized = slug.Trim().ToLowerInvariant();

        var store = await _db.Tenants.AsNoTracking()
            .Where(t => t.Slug == normalized && t.Status == "Active" && t.IsPublished)
            .Select(t => new
            {
                t.Id,
                t.Slug,
                t.Name,
                AllowGuest = _db.StoreSettings
                    .Where(s => s.TenantId == t.Id)
                    .Select(s => s.AllowGuestCheckout)
                    .FirstOrDefault(),
                Currency = _db.StoreSettings
                    .Where(s => s.TenantId == t.Id)
                    .Select(s => s.Currency)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(ct);

        return store is null ? null : new StoreInfo(store.Id, store.Slug, store.Name, store.AllowGuest, store.Currency ?? "EGP");
    }
}
