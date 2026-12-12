using Demo_BLL.DTOs.Common;
using Demo_BLL.DTOs.Customers;

namespace Demo_BLL.Interfaces;

public interface ICustomerProfileService
{
    Task<CustomerProfileDto?> GetAsync(Guid tenantId, Guid userId, CancellationToken ct = default);

    /// <summary>Updates the account (name, phone) and this store's Customer row. Other stores keep their own copy.</summary>
    Task<OperationResult> UpdateAsync(Guid tenantId, Guid userId, UpdateProfileRequest request, CancellationToken ct = default);
}
