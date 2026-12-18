using Demo_BLL.DTOs.Common;
using Demo_BLL.DTOs.Customers;
using Demo_BLL.Interfaces;
using Demo_DAL.Contexts;
using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo_BLL.Services.Customers;

internal sealed class CustomerAddressService : ICustomerAddressService
{
    private const int MaxAddresses = 10;
    private const string NoCustomer = "كمّل بياناتك (رقم التليفون) من صفحة حسابي الأول.";
    private const string NotFound = "العنوان غير موجود.";
    private const string Generic = "حصل خطأ، حاول تاني.";

    private readonly AppDbContext _db;
    private readonly ICustomerAuthService _customers;

    public CustomerAddressService(AppDbContext db, ICustomerAuthService customers)
    {
        _db = db;
        _customers = customers;
    }

    public async Task<IReadOnlyList<AddressDto>?> ListAsync(Guid tenantId, Guid userId, CancellationToken ct = default)
    {
        var customerId = await _customers.GetCustomerIdAsync(tenantId, userId, ct);
        if (customerId is null)
            return null;

        var cid = customerId.Value;
        return await _db.Addresses.AsNoTracking()
            .Where(a => a.TenantId == tenantId && a.CustomerId == cid)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Label).ThenBy(a => a.Id)
            .Select(a => new AddressDto(a.Id, a.Label, a.City, a.Area, a.AddressLine, a.IsDefault))
            .ToListAsync(ct);
    }

    public async Task<AddressDto?> GetAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct = default)
    {
        var customerId = await _customers.GetCustomerIdAsync(tenantId, userId, ct);
        if (customerId is null)
            return null;

        var cid = customerId.Value;
        return await _db.Addresses.AsNoTracking()
            .Where(a => a.Id == addressId && a.TenantId == tenantId && a.CustomerId == cid)
            .Select(a => new AddressDto(a.Id, a.Label, a.City, a.Area, a.AddressLine, a.IsDefault))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<OperationResult> CreateAsync(Guid tenantId, Guid userId, SaveAddressRequest request, CancellationToken ct = default)
    {
        var error = Validate(request, out var clean);
        if (error is not null)
            return OperationResult.Fail(error);

        var customerId = await _customers.GetCustomerIdAsync(tenantId, userId, ct);
        if (customerId is null)
            return OperationResult.Fail(NoCustomer);
        var cid = customerId.Value;

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var count = await _db.Addresses.CountAsync(a => a.TenantId == tenantId && a.CustomerId == cid, ct);
            if (count >= MaxAddresses)
                return OperationResult.Fail($"مينفعش تضيف أكتر من {MaxAddresses} عناوين.");

            var makeDefault = clean.IsDefault || count == 0; // the first address is always the default
            if (makeDefault)
                await ClearDefaultAsync(tenantId, cid, null, ct);

            _db.Addresses.Add(new Address
            {
                TenantId = tenantId,
                CustomerId = cid,
                Label = clean.Label,
                City = clean.City,
                Area = clean.Area,
                AddressLine = clean.AddressLine,
                IsDefault = makeDefault
            });
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return OperationResult.Success();
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();
            return OperationResult.Fail(Generic);
        }
    }

    public async Task<OperationResult> UpdateAsync(Guid tenantId, Guid userId, Guid addressId, SaveAddressRequest request, CancellationToken ct = default)
    {
        var error = Validate(request, out var clean);
        if (error is not null)
            return OperationResult.Fail(error);

        var address = await FindOwnedAsync(tenantId, userId, addressId, ct);
        if (address is null)
            return OperationResult.Fail(NotFound);

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            address.Label = clean.Label;
            address.City = clean.City;
            address.Area = clean.Area;
            address.AddressLine = clean.AddressLine;

            // The checkbox can only turn "default" on; another address has to be chosen to replace the default.
            if (clean.IsDefault && !address.IsDefault)
            {
                await ClearDefaultAsync(tenantId, address.CustomerId, address.Id, ct);
                address.IsDefault = true;
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return OperationResult.Success();
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();
            return OperationResult.Fail(Generic);
        }
    }

    public async Task<OperationResult> SetDefaultAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct = default)
    {
        var address = await FindOwnedAsync(tenantId, userId, addressId, ct);
        if (address is null)
            return OperationResult.Fail(NotFound);
        if (address.IsDefault)
            return OperationResult.Success();

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await ClearDefaultAsync(tenantId, address.CustomerId, address.Id, ct);
            address.IsDefault = true;
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return OperationResult.Success();
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();
            return OperationResult.Fail(Generic);
        }
    }

    public async Task<OperationResult> DeleteAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct = default)
    {
        var address = await FindOwnedAsync(tenantId, userId, addressId, ct);
        if (address is null)
            return OperationResult.Fail(NotFound);

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var wasDefault = address.IsDefault;
            var customerId = address.CustomerId;
            _db.Addresses.Remove(address);
            await _db.SaveChangesAsync(ct);

            // Orders keep their own address snapshot, so deleting is safe. Keep one default if any address is left.
            if (wasDefault)
            {
                var next = await _db.Addresses
                    .Where(a => a.TenantId == tenantId && a.CustomerId == customerId)
                    .OrderBy(a => a.Id)
                    .FirstOrDefaultAsync(ct);
                if (next is not null)
                {
                    next.IsDefault = true;
                    await _db.SaveChangesAsync(ct);
                }
            }

            await tx.CommitAsync(ct);
            return OperationResult.Success();
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();
            return OperationResult.Fail(Generic);
        }
    }

    private async Task<Address?> FindOwnedAsync(Guid tenantId, Guid userId, Guid addressId, CancellationToken ct)
    {
        var customerId = await _customers.GetCustomerIdAsync(tenantId, userId, ct);
        if (customerId is null)
            return null;

        var cid = customerId.Value;
        return await _db.Addresses.FirstOrDefaultAsync(
            a => a.Id == addressId && a.TenantId == tenantId && a.CustomerId == cid, ct);
    }

    private Task<int> ClearDefaultAsync(Guid tenantId, Guid customerId, Guid? exceptId, CancellationToken ct) =>
        _db.Addresses
            .Where(a => a.TenantId == tenantId && a.CustomerId == customerId && a.IsDefault && a.Id != exceptId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.IsDefault, false), ct);

    private static string? Validate(SaveAddressRequest r, out SaveAddressRequest clean)
    {
        var city = r.City?.Trim();
        var line = r.AddressLine?.Trim();
        var area = string.IsNullOrWhiteSpace(r.Area) ? null : r.Area.Trim();
        var label = string.IsNullOrWhiteSpace(r.Label) ? null : r.Label.Trim();
        clean = new SaveAddressRequest(label, city ?? string.Empty, area, line ?? string.Empty, r.IsDefault);

        if (string.IsNullOrEmpty(city)) return "المدينة مطلوبة.";
        if (string.IsNullOrEmpty(line)) return "العنوان بالتفصيل مطلوب.";
        if (city.Length > 100 || (area?.Length ?? 0) > 100 || (label?.Length ?? 0) > 50 || line.Length > 300)
            return "فيه حقل أطول من المسموح.";
        return null;
    }
}
