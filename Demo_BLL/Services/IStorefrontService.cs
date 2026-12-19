using Demo_BLL.Models;

namespace Demo_BLL.Services;

public interface IStorefrontService
{
    Task<List<StorefrontInfo>> GetOpenStoresAsync(string? search = null);
    Task<StorefrontInfo?> GetStoreBySlugAsync(string slug);
    Task<List<CategoryCount>> GetCategoriesAsync(Guid tenantId);
    Task<List<ProductDto>> GetProductsAsync(Guid tenantId, ProductFilter filter);
    Task<List<ProductDto>> GetNewArrivalsAsync(Guid tenantId, int take = 4);
    Task<ProductDto?> GetProductAsync(Guid tenantId, Guid productId);
    Task<List<ProductDto>> GetRelatedAsync(Guid tenantId, Guid productId, int take = 3);
}
