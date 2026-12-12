using Demo_BLL.DTOs.Auth;
using Demo_BLL.DTOs.Customers;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Customers;

internal sealed class CustomerAuthService : ICustomerAuthService
{
    private const string PhoneTaken = "رقم التليفون ده مسجل بالفعل في المتجر ده.";

    private readonly AppDbContext _db;
    private readonly IUserAuthService _users;

    public CustomerAuthService(AppDbContext db, IUserAuthService users)
    {
        _db = db;
        _users = users;
    }

    public async Task<CustomerAuthResult> RegisterAsync(Guid tenantId, CustomerRegisterRequest request, CancellationToken ct = default)
    {
        var fullName = request.FullName?.Trim();
        if (string.IsNullOrEmpty(fullName))
            return CustomerAuthResult.Fail("الاسم مطلوب.");

        var phone = PhoneNumber.Normalize(request.Phone);
        if (phone is null)
            return CustomerAuthResult.Fail("رقم التليفون غير صالح.");

        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();

        // The phone is unique per store. It may only be reused by a guest record that has the same email
        // (that is how an earlier guest order gets attached to the new account).
        var byPhone = await _db.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == phone, ct);
        if (byPhone is not null && !IsLinkableGuest(byPhone, email))
            return CustomerAuthResult.Fail(PhoneTaken);

        var created = await _users.RegisterAsync(new RegisterUserRequest(email, request.Password, fullName, phone), ct);
        if (!created.Succeeded)
            return CustomerAuthResult.Fail(created.Error!);

        var customerId = await EnsureCustomerAsync(tenantId, created.User!.Id, ct);
        return CustomerAuthResult.Success(created.User!, customerId);
    }

    public async Task<CustomerAuthResult> LoginAsync(Guid tenantId, string email, string password, CancellationToken ct = default)
    {
        var auth = await _users.ValidateCredentialsAsync(email, password, ct);
        if (!auth.Succeeded)
            return CustomerAuthResult.Fail(auth.Error!);

        var customerId = await EnsureCustomerAsync(tenantId, auth.User!.Id, ct);
        return CustomerAuthResult.Success(auth.User!, customerId);
    }

    public Task<Guid?> GetCustomerIdAsync(Guid tenantId, Guid userId, CancellationToken ct = default) =>
        _db.Customers.AsNoTracking()
            .Where(c => c.TenantId == tenantId && c.UserId == userId)
            .Select(c => (Guid?)c.Id)
            .FirstOrDefaultAsync(ct);

    public async Task<Guid?> EnsureCustomerAsync(Guid tenantId, Guid userId, CancellationToken ct = default)
    {
        var existing = await GetCustomerIdAsync(tenantId, userId, ct);
        if (existing.HasValue)
            return existing;

        var user = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId && u.Status == "Active")
            .Select(u => new { u.Email, u.FullName, u.Phone })
            .FirstOrDefaultAsync(ct);
        if (user is null)
            return null;

        var phone = PhoneNumber.Normalize(user.Phone);
        if (phone is null)
            return null; // e.g. an owner account without a phone; the profile page will ask for it later

        try
        {
            var byPhone = await _db.Customers.FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Phone == phone, ct);
            if (byPhone is not null)
            {
                if (!IsLinkableGuest(byPhone, user.Email))
                    return null;

                byPhone.UserId = userId;
                await _db.SaveChangesAsync(ct);
                return byPhone.Id;
            }

            var customer = new Customer
            {
                TenantId = tenantId,
                UserId = userId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = phone,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync(ct);
            return customer.Id;
        }
        catch (DbUpdateException)
        {
            // A parallel request created it first (unique index): read what is there now.
            _db.ChangeTracker.Clear();
            return await GetCustomerIdAsync(tenantId, userId, ct);
        }
    }

    internal static bool IsLinkableGuest(Customer c, string email) =>
        c.UserId is null && string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase);
}
