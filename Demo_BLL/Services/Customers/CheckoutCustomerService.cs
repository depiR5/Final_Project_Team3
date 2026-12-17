using System.Net.Mail;
using Demo_BLL.DTOs.Customers;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Customers;

internal sealed class CheckoutCustomerService : ICheckoutCustomerService
{
    private const string Generic = "حصل خطأ، حاول تاني.";

    private readonly AppDbContext _db;
    private readonly ICustomerAuthService _customers;
    private readonly ICustomerAddressService _addresses;

    public CheckoutCustomerService(AppDbContext db, ICustomerAuthService customers, ICustomerAddressService addresses)
    {
        _db = db;
        _customers = customers;
        _addresses = addresses;
    }

    public async Task<CheckoutCustomerResult> ResolveAsync(CheckoutCustomerRequest request, CancellationToken ct = default)
    {
        var fullName = request.FullName?.Trim();
        if (string.IsNullOrEmpty(fullName))
            return CheckoutCustomerResult.Fail("الاسم مطلوب.");
        if (fullName.Length > 150)
            return CheckoutCustomerResult.Fail("الاسم طويل جدًا.");

        var phone = PhoneNumber.Normalize(request.Phone);
        if (phone is null)
            return CheckoutCustomerResult.Fail("رقم التليفون غير صالح.");

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
        if (email is not null && (email.Length > 256 || !MailAddress.TryCreate(email, out var parsed) || parsed.Address != email))
            return CheckoutCustomerResult.Fail("البريد الإلكتروني غير صالح.");

        return request.UserId is Guid userId
            ? await ResolveSignedInAsync(request.TenantId, userId, phone, ct)
            : await ResolveGuestAsync(request.TenantId, fullName, phone, email, ct);
    }

    public async Task<CheckoutPrefillDto?> GetPrefillAsync(Guid tenantId, Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId && u.Status == "Active")
            .Select(u => new { u.FullName, u.Phone, u.Email })
            .FirstOrDefaultAsync(ct);
        if (user is null)
            return null;

        var addresses = await _addresses.ListAsync(tenantId, userId, ct) ?? [];
        return new CheckoutPrefillDto(user.FullName, user.Phone, user.Email, addresses);
    }

    private async Task<CheckoutCustomerResult> ResolveSignedInAsync(Guid tenantId, Guid userId, string phone, CancellationToken ct)
    {
        var customerId = await _customers.EnsureCustomerAsync(tenantId, userId, ct);

        if (customerId is null)
        {
            // The account has no phone yet (e.g. an owner account): take it from the checkout form.
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Status == "Active", ct);
            if (user is null)
                return CheckoutCustomerResult.Fail("الحساب غير موجود.", requiresSignIn: true);

            if (string.IsNullOrWhiteSpace(user.Phone))
            {
                user.Phone = phone;
                await _db.SaveChangesAsync(ct);
                customerId = await _customers.EnsureCustomerAsync(tenantId, userId, ct);
            }
        }

        return customerId is null
            ? CheckoutCustomerResult.Fail("مش قادرين نربط بيانات حسابك بالمتجر ده. راجع رقم التليفون في صفحة حسابي.")
            : CheckoutCustomerResult.Success(customerId.Value, isGuest: false);
    }

    private async Task<CheckoutCustomerResult> ResolveGuestAsync(Guid tenantId, string fullName, string phone, string? email, CancellationToken ct)
    {
        var allowed = await _db.StoreSettings.AsNoTracking()
            .AnyAsync(s => s.TenantId == tenantId && s.AllowGuestCheckout, ct);
        if (!allowed)
            return CheckoutCustomerResult.Fail("الشراء كضيف غير متاح في المتجر ده. سجّل دخول عشان تكمّل.", requiresSignIn: true);

        var existing = await FindByPhoneAsync(tenantId, phone, ct);
        if (existing is not null)
            return FromExisting(existing.Value);

        try
        {
            var guest = new Customer
            {
                TenantId = tenantId,
                UserId = null,
                FullName = fullName,
                Email = email,
                Phone = phone,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.Customers.Add(guest);
            await _db.SaveChangesAsync(ct);
            return CheckoutCustomerResult.Success(guest.Id, isGuest: true);
        }
        catch (DbUpdateException)
        {
            // Two checkouts with the same phone at the same moment: use the row that won.
            _db.ChangeTracker.Clear();
            var winner = await FindByPhoneAsync(tenantId, phone, ct);
            return winner is not null ? FromExisting(winner.Value) : CheckoutCustomerResult.Fail(Generic);
        }
    }

    // An existing guest row is reused as-is: its email/name are never overwritten here, because the email
    // is what later links a guest row to a newly registered account.
    private static CheckoutCustomerResult FromExisting((Guid Id, Guid? UserId) c) =>
        c.UserId is null
            ? CheckoutCustomerResult.Success(c.Id, isGuest: true)
            : CheckoutCustomerResult.Fail("رقم التليفون ده تابع لحساب. سجّل دخول عشان تكمّل.", requiresSignIn: true);

    private async Task<(Guid Id, Guid? UserId)?> FindByPhoneAsync(Guid tenantId, string phone, CancellationToken ct)
    {
        var row = await _db.Customers.AsNoTracking()
            .Where(c => c.TenantId == tenantId && c.Phone == phone)
            .Select(c => new { c.Id, c.UserId })
            .FirstOrDefaultAsync(ct);
        return row is null ? null : (row.Id, row.UserId);
    }
}
