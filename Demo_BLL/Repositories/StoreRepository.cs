using Demo_BLL.DTOs;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Repositories
{
    internal class StoreRepository : IStoreRepository
    {
        private const string BrandOwnerRole = "BrandOwner";
        private const int MaxRows = 200;

        private readonly AppDbContext _db;

        public StoreRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Tenant?> GetOwnedTenantAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var query =
                from m in _db.TenantMemberships
                join r in _db.Roles on m.RoleId equals r.Id
                join t in _db.Tenants on m.TenantId equals t.Id
                where m.UserId == userId
                      && m.Status == "Active"
                      && r.Name == BrandOwnerRole
                      && t.Status != "Deleted"
                orderby m.CreatedAtUtc
                select t;

            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<StoreSetting?> GetSettingAsync(Guid tenantId, CancellationToken cancellationToken = default)
            => _db.StoreSettings.FirstOrDefaultAsync(s => s.TenantId == tenantId, cancellationToken);

        public Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
            => _db.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Slug == slug && t.Status != "Deleted", cancellationToken);

        public Task<bool> IsMemberAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default)
            => _db.TenantMemberships.AnyAsync(
                m => m.TenantId == tenantId && m.UserId == userId && m.Status == "Active", cancellationToken);

        public async Task<bool> SlugTakenAsync(string slug, Guid? exceptTenantId, CancellationToken cancellationToken = default)
        {
            var used = await _db.Tenants.AnyAsync(
                t => t.Slug == slug && (exceptTenantId == null || t.Id != exceptTenantId), cancellationToken);
            if (used)
                return true;

            return await _db.ReservedSlugs.AnyAsync(r => r.Slug == slug, cancellationToken);
        }

        public async Task<int> GetOrCreateBrandOwnerRoleIdAsync(CancellationToken cancellationToken = default)
        {
            // Code First creates no seed data, so the role is created on first use. If the database was built
            // from Localy_DB.sql the role already exists and is simply reused.
            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == BrandOwnerRole, cancellationToken);
            if (role is not null)
                return role.Id;

            role = new Role { Name = BrandOwnerRole, Description = "Full control of the tenant" };
            _db.Roles.Add(role);
            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Someone else created it at the same moment (unique index on Roles.Name).
                _db.Entry(role).State = EntityState.Detached;
                role = await _db.Roles.FirstAsync(r => r.Name == BrandOwnerRole, cancellationToken);
            }

            return role.Id;
        }

        public async Task CreateStoreAsync(Tenant tenant, StoreSetting setting, TenantMembership membership, CancellationToken cancellationToken = default)
        {
            _db.Tenants.Add(tenant);
            _db.StoreSettings.Add(setting);
            _db.TenantMemberships.Add(membership);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task AddSettingAsync(StoreSetting setting, CancellationToken cancellationToken = default)
        {
            _db.StoreSettings.Add(setting);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => _db.SaveChangesAsync(cancellationToken);

        public async Task<IReadOnlyList<ProductRowDto>> ListProductsAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            var query =
                from p in _db.Products.AsNoTracking()
                where p.TenantId == tenantId
                join c in _db.Categories on p.CategoryId equals (Guid?)c.Id into categories
                from c in categories.DefaultIfEmpty()
                orderby p.CreatedAtUtc descending
                select new ProductRowDto( p.Id, p.Name, p.SKU, c != null ? c.Name : null, p.Price, p.Currency, p.StockQty, p.Status);



            return await query.Take(MaxRows).ToListAsync(cancellationToken);
        }

        public async Task<OrdersPageDto> ListOrdersAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            var orders = await _db.Orders.AsNoTracking()
                .Where(o => o.TenantId == tenantId)
                .OrderByDescending(o => o.CreatedAtUtc)
                .Take(MaxRows)
                .Select(o => new OrderRowDto( o.Id, o.OrderNumber, o.CustomerNameSnapshot, o.GrandTotal, o.PaymentStatus, o.Status, o.CreatedAtUtc))

                .ToListAsync(cancellationToken);

            var counts = await _db.Orders.AsNoTracking()
                .Where(o => o.TenantId == tenantId)
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);

            return new OrdersPageDto { Orders = orders, StatusCounts = counts };
        }

        public async Task<IReadOnlyList<CustomerRowDto>> ListCustomersAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            return await _db.Customers.AsNoTracking()
                .Where(c => c.TenantId == tenantId)
                .OrderBy(c => c.FullName)
                .Take(MaxRows)
                .Select(c => new CustomerRowDto(
                    c.FullName,
                    c.Phone,
                    c.Email,
                    _db.Orders.Count(o => o.TenantId == tenantId && o.CustomerId == c.Id),
                    _db.Orders.Where(o => o.TenantId == tenantId && o.CustomerId == c.Id).Sum(o => (decimal?)o.GrandTotal) ?? 0m,
                    _db.Orders.Where(o => o.TenantId == tenantId && o.CustomerId == c.Id).Max(o => (DateTime?)o.CreatedAtUtc)))
                .ToListAsync(cancellationToken);
        }

        public Task<Product?> GetProductByIdAsync(Guid tenantId, Guid productId, CancellationToken cancellationToken = default)
    => _db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.TenantId == tenantId, cancellationToken);

        public Task<bool> ProductSkuExistsAsync(Guid tenantId, string sku, Guid? exceptProductId, CancellationToken cancellationToken = default)
            => _db.Products.AnyAsync(
                p => p.TenantId == tenantId
                     && p.SKU == sku
                     && (exceptProductId == null || p.Id != exceptProductId),
                cancellationToken);

        public Task<bool> ProductSlugExistsAsync(Guid tenantId, string slug, Guid? exceptProductId, CancellationToken cancellationToken = default)
            => _db.Products.AnyAsync(
                p => p.TenantId == tenantId
                     && p.Slug == slug
                     && (exceptProductId == null || p.Id != exceptProductId),
                cancellationToken);

        public Task AddProductAsync(Product product, CancellationToken cancellationToken = default)
        {
            _db.Products.Add(product);
            return Task.CompletedTask;
        }

        public Task RemoveProductAsync(Product product, CancellationToken cancellationToken = default)
        {
            _db.Products.Remove(product);
            return Task.CompletedTask;
        }


        public Task<Order?> GetOrderByIdAsync(Guid tenantId, Guid orderId, CancellationToken cancellationToken = default)
    => _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId, cancellationToken);

        public async Task<IReadOnlyList<OrderItemDto>> ListOrderItemsAsync(Guid tenantId, Guid orderId, CancellationToken cancellationToken = default)
            => await _db.OrderItems.AsNoTracking()
                .Where(i => i.TenantId == tenantId && i.OrderId == orderId)
                .Select(i => new OrderItemDto(
                    i.Id,
                    i.ProductId,
                    i.ProductNameSnapshot,
                    i.SKUSnapshot,
                    i.UnitPrice,
                    i.Quantity,
                    i.LineTotal))
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<OrderStatusHistoryDto>> ListOrderStatusHistoryAsync(Guid tenantId, Guid orderId, CancellationToken cancellationToken = default)
            => await _db.OrderStatusHistory.AsNoTracking()
                .Where(h => h.TenantId == tenantId && h.OrderId == orderId)
                .OrderByDescending(h => h.ChangedAtUtc)
                .ThenByDescending(h => h.Id)
                .Select(h => new OrderStatusHistoryDto(
                    h.Id,
                    h.FromStatus,
                    h.ToStatus,
                    h.ChangedByUserId,
                    h.ChangedAtUtc,
                    h.Note))
                .ToListAsync(cancellationToken);

        public Task AddOrderStatusHistoryAsync(OrderStatusHistory history, CancellationToken cancellationToken = default)
        {
            _db.OrderStatusHistory.Add(history);
            return Task.CompletedTask;
        }


    }
}
