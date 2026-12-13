using Demo_BLL.Models;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Demo_BLL.Services;

public class StorefrontService : IStorefrontService
{
    private const string DefaultAccent = "#226b52";
    private readonly AppDbContext _db;
    public StorefrontService(AppDbContext db) => _db = db;

    // ---------- المتاجر ----------
    public async Task<List<StorefrontInfo>> GetOpenStoresAsync(string? search = null)
    {
        var q = _db.Tenants.AsNoTracking().Where(t => t.Status == "Active" && t.IsPublished);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(t => t.Name.Contains(term) || t.Slug.Contains(term) ||
                             _db.Products.Any(p => p.TenantId == t.Id && p.Status == "Published" && p.Name.Contains(term)));
        }
        var tenants = await q.OrderBy(t => t.Name).ToListAsync();
        var ids = tenants.Select(t => t.Id).ToList();
        var settings = await _db.StoreSettings.AsNoTracking().Where(s => ids.Contains(s.TenantId)).ToListAsync();
        return tenants.Select(t => ToInfo(t, settings.FirstOrDefault(s => s.TenantId == t.Id))).ToList();
    }

    public async Task<StorefrontInfo?> GetStoreBySlugAsync(string slug)
    {
        var t = await _db.Tenants.AsNoTracking().FirstOrDefaultAsync(x => x.Slug == slug && x.Status != "Deleted");
        if (t == null) return null;
        var s = await _db.StoreSettings.AsNoTracking().FirstOrDefaultAsync(x => x.TenantId == t.Id);
        return ToInfo(t, s);
    }

    private static StorefrontInfo ToInfo(Tenant t, StoreSetting? s) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Slug = t.Slug,
        Status = t.Status,
        IsPublished = t.IsPublished,
        Description = s?.Description ?? string.Empty,
        AccentColor = ReadAccent(s?.ThemeJson),
        Currency = s?.Currency ?? "EGP",
        ShippingFlatFee = s?.ShippingFlatFee ?? 0,
        AllowGuestCheckout = s?.AllowGuestCheckout ?? true
    };

    // ThemeJson مثلًا {"accent":"#226b52"}. بنتأكد إنه hex صحيح لأنه بيتحط في style
    private static string ReadAccent(string? themeJson)
    {
        if (string.IsNullOrWhiteSpace(themeJson)) return DefaultAccent;
        try
        {
            using var doc = JsonDocument.Parse(themeJson);
            foreach (var name in new[] { "accent", "accentColor", "primaryColor" })
            {
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String)
                {
                    var c = v.GetString();
                    if (c != null && Regex.IsMatch(c, "^#[0-9a-fA-F]{6}$")) return c;
                }
            }
        }
        catch (JsonException) { }
        return DefaultAccent;
    }

    // ---------- المنتجات: الزبون يشوف Published بس (Draft وArchived مخفية) ----------
    private IQueryable<Product> Visible(Guid tenantId) =>
        _db.Products.AsNoTracking().Where(p => p.TenantId == tenantId && p.Status == "Published");

    public async Task<List<CategoryCount>> GetCategoriesAsync(Guid tenantId)
    {
        var counts = await Visible(tenantId)
            .Where(p => p.CategoryId != null)
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToListAsync();
        var cats = await _db.Categories.AsNoTracking()
            .Where(c => c.TenantId == tenantId && c.IsActive)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .ToListAsync();
        return cats
            .Select(c => new CategoryCount(c.Name, c.Slug, counts.FirstOrDefault(x => x.CategoryId == c.Id)?.Count ?? 0))
            .Where(c => c.Count > 0)
            .ToList();
    }

    public async Task<List<ProductDto>> GetProductsAsync(Guid tenantId, ProductFilter f)
    {
        var q = Visible(tenantId);

        if (!string.IsNullOrWhiteSpace(f.CategorySlug))
        {
            var catId = await _db.Categories.AsNoTracking()
                .Where(c => c.TenantId == tenantId && c.Slug == f.CategorySlug)
                .Select(c => (Guid?)c.Id).FirstOrDefaultAsync();
            if (catId == null) return new List<ProductDto>();
            q = q.Where(p => p.CategoryId == catId);
        }
        if (!string.IsNullOrWhiteSpace(f.Query))
        {
            var t = f.Query.Trim();
            q = q.Where(p => p.Name.Contains(t) || p.SKU.Contains(t));
        }
        if (f.MinPrice.HasValue) q = q.Where(p => p.Price >= f.MinPrice.Value);
        if (f.MaxPrice.HasValue) q = q.Where(p => p.Price <= f.MaxPrice.Value);
        if (f.InStockOnly) q = q.Where(p => p.StockQty > 0);

        q = f.Sort switch
        {
            ProductSort.PriceLow => q.OrderBy(p => p.Price),
            ProductSort.PriceHigh => q.OrderByDescending(p => p.Price),
            _ => q.OrderByDescending(p => p.CreatedAtUtc)
        };
        return await ToDtosAsync(tenantId, await q.ToListAsync());
    }

    public async Task<List<ProductDto>> GetNewArrivalsAsync(Guid tenantId, int take = 4) =>
        await ToDtosAsync(tenantId, await Visible(tenantId).OrderByDescending(p => p.CreatedAtUtc).Take(take).ToListAsync());

    public async Task<ProductDto?> GetProductAsync(Guid tenantId, Guid productId)
    {
        var p = await Visible(tenantId).FirstOrDefaultAsync(x => x.Id == productId);
        if (p == null) return null;
        return (await ToDtosAsync(tenantId, new List<Product> { p })).First();
    }

    public async Task<List<ProductDto>> GetRelatedAsync(Guid tenantId, Guid productId, int take = 3) =>
        await ToDtosAsync(tenantId, await Visible(tenantId).Where(p => p.Id != productId)
            .OrderByDescending(p => p.CreatedAtUtc).Take(take).ToListAsync());

    private async Task<List<ProductDto>> ToDtosAsync(Guid tenantId, List<Product> products)
    {
        var cats = await _db.Categories.AsNoTracking().Where(c => c.TenantId == tenantId).ToListAsync();
        return products.Select(p =>
        {
            var c = cats.FirstOrDefault(x => x.Id == p.CategoryId);
            return new ProductDto
            {
                Id = p.Id,
                TenantId = p.TenantId,
                Sku = p.SKU,
                Name = p.Name,
                Slug = p.Slug,
                Description = p.Description ?? string.Empty,
                Price = p.Price,
                Stock = p.StockQty,
                CategoryName = c?.Name ?? "Other",
                CategorySlug = c?.Slug ?? string.Empty,
                CreatedAtUtc = p.CreatedAtUtc
            };
        }).ToList();
    }
}
