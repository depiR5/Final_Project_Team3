using Demo_BLL.DTOs.Common;
using Demo_BLL.DTOs.Customers;

namespace Demo_BLL.Interfaces;

/// <summary>
/// Address book of the signed-in account in ONE store. Every method is scoped to the Customer row
/// of (tenantId, userId), so an address id from another customer is simply "not found".
/// </summary>
public interface ICustomerAddressService
{
    /// <summary>Default address first. Null when the account has no Customer row in this store yet.</summary>
    Task<IReadOnlyList<AddressDto>?> ListAsync(Guid tenantId, Guid userId, CancellationToken ct = default);

    Task<AddressDto?> GetAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct = default);
    Task<OperationResult> CreateAsync(Guid tenantId, Guid userId, SaveAddressRequest request, CancellationToken ct = default);
    Task<OperationResult> UpdateAsync(Guid tenantId, Guid userId, Guid addressId, SaveAddressRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct = default);
    Task<OperationResult> SetDefaultAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct = default);
}
