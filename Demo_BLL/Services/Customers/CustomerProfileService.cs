using Demo_BLL.DTOs.Common;
using Demo_BLL.DTOs.Customers;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Customers;

internal sealed class CustomerProfileService : ICustomerProfileService
{
    private const string PhoneTaken = "رقم التليفون ده مسجل بالفعل في المتجر ده.";

    private readonly AppDbContext _db;
    private readonly ICustomerAuthService _customers;

    public CustomerProfileService(AppDbContext db, ICustomerAuthService customers)
    {
        _db = db;
        _customers = customers;
    }

    public async Task<CustomerProfileDto?> GetAsync(Guid tenantId, Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId && u.Status == "Active")
            .Select(u => new { u.Email, u.FullName, u.Phone })
            .FirstOrDefaultAsync(ct);
        if (user is null)
            return null;

        var hasCustomer = await _db.Customers.AnyAsync(c => c.TenantId == tenantId && c.UserId == userId, ct);
        return new CustomerProfileDto(userId, user.Email, user.FullName, user.Phone, hasCustomer);
    }

    public async Task<OperationResult> UpdateAsync(Guid tenantId, Guid userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var fullName = request.FullName?.Trim();
        if (string.IsNullOrEmpty(fullName))
            return OperationResult.Fail("الاسم مطلوب.");
        if (fullName.Length > 150)
            return OperationResult.Fail("الاسم طويل جدًا.");

        var phone = PhoneNumber.Normalize(request.Phone);
        if (phone is null)
            return OperationResult.Fail("رقم التليفون غير صالح.");

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Status == "Active", ct);
        if (user is null)
            return OperationResult.Fail("الحساب غير موجود.");

        var own = await _db.Customers.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.UserId == userId, ct);

        // The phone is unique per store. Without a Customer row yet, a guest record with the same
        // phone AND email can still be linked (done by EnsureCustomerAsync below).
        var ownId = own?.Id;
        var other = await _db.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == phone && (ownId == null || c.Id != ownId), ct);
        if (other is not null && (own is not null || !CustomerAuthService.IsLinkableGuest(other, user.Email)))
            return OperationResult.Fail(PhoneTaken);

        user.FullName = fullName;
        user.Phone = phone;
        if (own is not null)
        {
            own.FullName = fullName;
            own.Phone = phone;
        }

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();
            return OperationResult.Fail(PhoneTaken);
        }

        if (own is null)
            await _customers.EnsureCustomerAsync(tenantId, userId, ct);

        return OperationResult.Success();
    }
}
