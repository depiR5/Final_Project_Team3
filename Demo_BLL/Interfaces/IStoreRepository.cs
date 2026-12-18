using Demo_BLL.DTOs;
using Demo_DAL.Models;

namespace Demo_BLL.Interfaces
{
    public interface IStoreRepository
    {
        /// <summary>The store the user owns (BrandOwner membership), tracked for updates; null if none.</summary>
        Task<Tenant?> GetOwnedTenantAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<StoreSetting?> GetSettingAsync(Guid tenantId, CancellationToken cancellationToken = default);

        Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

        Task<bool> IsMemberAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);

        /// <summary>True when another store uses the link or it is reserved.</summary>
        Task<bool> SlugTakenAsync(string slug, Guid? exceptTenantId, CancellationToken cancellationToken = default);

        Task<int> GetOrCreateBrandOwnerRoleIdAsync(CancellationToken cancellationToken = default);

        /// <summary>Inserts the store, its settings and the owner's membership in one save.</summary>
        Task CreateStoreAsync(Tenant tenant, StoreSetting setting, TenantMembership membership, CancellationToken cancellationToken = default);

        Task AddSettingAsync(StoreSetting setting, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);
        
        Task<IReadOnlyList<ProductRowDto>> ListProductsAsync(Guid tenantId, CancellationToken cancellationToken = default);

        Task<OrdersPageDto> ListOrdersAsync(Guid tenantId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CustomerRowDto>> ListCustomersAsync(Guid tenantId, CancellationToken cancellationToken = default);

        Task<Product?> GetProductByIdAsync(Guid tenantId, Guid productId, CancellationToken cancellationToken = default);


        Task<bool> ProductSkuExistsAsync(Guid tenantId, string sku, Guid? exceptProductId, CancellationToken cancellationToken = default);

        Task<bool> ProductSlugExistsAsync(Guid tenantId, string slug, Guid? exceptProductId, CancellationToken cancellationToken = default);


        Task AddProductAsync(Product product, CancellationToken cancellationToken = default);


        Task RemoveProductAsync(Product product, CancellationToken cancellationToken = default);



        Task<Order?> GetOrderByIdAsync(Guid tenantId, Guid orderId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<OrderItemDto>> ListOrderItemsAsync(Guid tenantId, Guid orderId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<OrderStatusHistoryDto>> ListOrderStatusHistoryAsync(Guid tenantId, Guid orderId, CancellationToken cancellationToken = default);
        Task AddOrderStatusHistoryAsync(OrderStatusHistory history, CancellationToken cancellationToken = default);


        


    }
}
