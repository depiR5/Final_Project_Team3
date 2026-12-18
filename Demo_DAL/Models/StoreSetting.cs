namespace Demo_DAL.Models;

public class StoreSetting
{
    public Guid TenantId { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? City { get; set; }
    public string? LogoObjectKey { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string Currency { get; set; } = null!;
    public string DefaultLocale { get; set; } = null!;
    public string? ThemeJson { get; set; }
    public decimal ShippingFlatFee { get; set; }
    public bool AllowGuestCheckout { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
