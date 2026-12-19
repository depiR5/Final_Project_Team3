using Demo_BLL.Models;

namespace Demo_BLL.Services;

public interface ICartService
{
    Task<CartSummary> GetCartAsync(Guid tenantId, CartOwner owner);
    Task<int> GetItemCountAsync(Guid tenantId, CartOwner owner);

    Task<CartResult> AddItemAsync(Guid tenantId, CartOwner owner, Guid productId, int quantity);
    Task<CartResult> ChangeQuantityAsync(Guid tenantId, CartOwner owner, Guid productId, int delta);
    Task<CartResult> RemoveItemAsync(Guid tenantId, CartOwner owner, Guid productId);
    Task<CartResult> ApplyCodeAsync(Guid tenantId, CartOwner owner, string? code);

    // الزبون شاف الأسعار الجديدة ووافق (بيتنادى قبل الانتقال للـ checkout)
    Task AcknowledgePricesAsync(Guid tenantId, CartOwner owner);

    // لما الضيف يسجل دخول في المتجر: نضم سلته لسلة حسابه
    Task MergeGuestCartAsync(Guid tenantId, string guestToken, Guid customerId);

    // اللي بيتسلم لطلعت (null لو السلة فاضية)
    Task<CheckoutHandoff?> GetCheckoutHandoffAsync(Guid tenantId, CartOwner owner);
}
