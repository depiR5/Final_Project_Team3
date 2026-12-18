using Demo_BLL.DTOs.Common;
using Demo_BLL.DTOs.Customers;

namespace Demo_BLL.Interfaces;

/// <summary>
/// Orders of the signed-in account in ONE store: every order whose Order.CustomerId is this account's Customer row
/// (including orders placed as a guest before the account was linked). Read-only.
/// </summary>
public interface ICustomerOrdersService
{
    /// <summary>Newest first. Empty when the account has no Customer row in this store.</summary>
    Task<PagedResult<OrderSummaryDto>> ListAsync(Guid tenantId, Guid userId, int page, int pageSize, CancellationToken ct = default);

    /// <summary>Null when the order does not exist or belongs to someone else.</summary>
    Task<OrderDetailsDto?> GetAsync(Guid tenantId, Guid userId, Guid orderId, CancellationToken ct = default);
}
