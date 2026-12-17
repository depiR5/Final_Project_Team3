namespace Demo_BLL.DTOs.Stores;

public sealed record StoreInfo(Guid Id, string Slug, string Name, bool AllowGuestCheckout, string Currency);
