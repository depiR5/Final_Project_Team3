namespace Demo_BLL.Models;

public enum ProductSort { Newest, PriceLow, PriceHigh }

// فلاتر الكتالوج: تصنيف (بالـ slug) + بحث + سعر + متاح فقط + ترتيب
public class ProductFilter
{
    public string? CategorySlug { get; set; }
    public string? Query { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool InStockOnly { get; set; }
    public ProductSort Sort { get; set; } = ProductSort.Newest;
}

public record CategoryCount(string Name, string Slug, int Count);

// بيانات المتجر للعرض: Tenant + StoreSetting
public class StorefrontInfo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;       // Draft / Active / Suspended / Deleted
    public bool IsPublished { get; set; }
    public string Description { get; set; } = string.Empty;
    public string AccentColor { get; set; } = "#226b52";
    public string Currency { get; set; } = "EGP";
    public decimal ShippingFlatFee { get; set; }
    public bool AllowGuestCheckout { get; set; } = true;

    // الزبون بيشتري بس لو المتجر Active ومنشور. غير كده = معاينة والشراء متوقف
    public bool IsOpen => Status == "Active" && IsPublished;
    public string? ClosedMessage => IsOpen ? null
        : Status == "Suspended" ? "This store is temporarily unavailable. Ordering is paused."
        : "This store is not published yet. Ordering is paused.";
}

public class ProductDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string CategoryName { get; set; } = "Other";
    public string CategorySlug { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
