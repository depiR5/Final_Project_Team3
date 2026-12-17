using Demo_BLL.DTOs.Common;
using Demo_BLL.DTOs.Customers;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Customers;

internal sealed class CustomerOrdersService : ICustomerOrdersService
{
    private const int MaxPageSize = 50;

    private readonly AppDbContext _db;
    private readonly ICustomerAuthService _customers;

    public CustomerOrdersService(AppDbContext db, ICustomerAuthService customers)
    {
        _db = db;
        _customers = customers;
    }

    public async Task<PagedResult<OrderSummaryDto>> ListAsync(Guid tenantId, Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var customerId = await _customers.GetCustomerIdAsync(tenantId, userId, ct);
        if (customerId is null)
            return new PagedResult<OrderSummaryDto>([], page, pageSize, 0);

        var cid = customerId.Value;
        var query = _db.Orders.AsNoTracking().Where(o => o.TenantId == tenantId && o.CustomerId == cid);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(o => o.CreatedAtUtc).ThenByDescending(o => o.OrderNumber)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.OrderNumber,
                o.Status,
                o.GrandTotal,
                _db.OrderItems.Where(i => i.TenantId == o.TenantId && i.OrderId == o.Id).Sum(i => i.Quantity),
                o.CreatedAtUtc))
            .ToListAsync(ct);

        return new PagedResult<OrderSummaryDto>(items, page, pageSize, total);
    }

    public async Task<OrderDetailsDto?> GetAsync(Guid tenantId, Guid userId, Guid orderId, CancellationToken ct = default)
    {
        var customerId = await _customers.GetCustomerIdAsync(tenantId, userId, ct);
        if (customerId is null)
            return null;

        var cid = customerId.Value;
        var order = await _db.Orders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId && o.TenantId == tenantId && o.CustomerId == cid, ct);
        if (order is null)
            return null;

        var items = await _db.OrderItems.AsNoTracking()
            .Where(i => i.TenantId == tenantId && i.OrderId == orderId)
            .OrderBy(i => i.ProductNameSnapshot)
            .Select(i => new OrderItemDto(i.ProductNameSnapshot, i.SKUSnapshot, i.UnitPrice, i.Quantity, i.LineTotal))
            .ToListAsync(ct);

        var history = await _db.OrderStatusHistory.AsNoTracking()
            .Where(h => h.TenantId == tenantId && h.OrderId == orderId)
            .OrderBy(h => h.ChangedAtUtc).ThenBy(h => h.Id)
            .Select(h => new OrderStatusEntryDto(h.ToStatus, h.ChangedAtUtc))
            .ToListAsync(ct);

        return new OrderDetailsDto(
            order.Id, order.OrderNumber, order.Status, order.PaymentMethod, order.PaymentStatus,
            order.Subtotal, order.DiscountTotal, order.ShippingTotal, order.GrandTotal,
            order.CustomerNameSnapshot, order.CustomerPhoneSnapshot, order.CustomerEmailSnapshot,
            order.ShipCity, order.ShipArea, order.ShipAddressLine, order.Notes, order.CreatedAtUtc,
            items, history);
    }
}
