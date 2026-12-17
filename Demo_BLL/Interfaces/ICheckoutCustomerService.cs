using Demo_BLL.DTOs.Customers;

namespace Demo_BLL.Interfaces;

/// <summary>The only thing the Checkout needs from the customer area.</summary>
public interface ICheckoutCustomerService
{
    /// <summary>
    /// Returns the Customer id to put on the Order: the account's Customer when signed in,
    /// otherwise a guest Customer (UserId = null) found or created by phone. Honors StoreSetting.AllowGuestCheckout.
    /// Order.Customer*Snapshot / Ship* must still be copied from the checkout form by the caller.
    /// </summary>
    Task<CheckoutCustomerResult> ResolveAsync(CheckoutCustomerRequest request, CancellationToken ct = default);

    /// <summary>Name, phone, email and saved addresses of the signed-in customer, or null.</summary>
    Task<CheckoutPrefillDto?> GetPrefillAsync(Guid tenantId, Guid userId, CancellationToken ct = default);
}
