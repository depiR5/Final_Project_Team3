namespace Demo_BLL.DTOs.Customers;

/// <summary>What the Checkout knows about the buyer. UserId = null means not signed in (guest).</summary>
public sealed record CheckoutCustomerRequest(Guid TenantId, Guid? UserId, string FullName, string Phone, string? Email);

public sealed class CheckoutCustomerResult
{
    public bool Succeeded { get; private init; }
    public string? Error { get; private init; }

    /// <summary>The value to store in Order.CustomerId.</summary>
    public Guid? CustomerId { get; private init; }
    public bool IsGuest { get; private init; }

    /// <summary>True when the buyer must sign in to continue (guests not allowed, or the phone belongs to an account).</summary>
    public bool RequiresSignIn { get; private init; }

    public static CheckoutCustomerResult Success(Guid customerId, bool isGuest) =>
        new() { Succeeded = true, CustomerId = customerId, IsGuest = isGuest };

    public static CheckoutCustomerResult Fail(string error, bool requiresSignIn = false) =>
        new() { Succeeded = false, Error = error, RequiresSignIn = requiresSignIn };
}

/// <summary>Data to pre-fill the Checkout form for a signed-in customer. Addresses: default first.</summary>
public sealed record CheckoutPrefillDto(string FullName, string? Phone, string Email, IReadOnlyList<AddressDto> Addresses)
{
    public AddressDto? DefaultAddress => Addresses.FirstOrDefault(a => a.IsDefault) ?? Addresses.FirstOrDefault();
}
