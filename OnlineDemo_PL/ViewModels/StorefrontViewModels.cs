using Demo_BLL.Models;

namespace OnlineDemo_PL.ViewModels;

// بيانات الـ header المشترك لكل صفحات المتجر (اسم، لون، عدد الأصناف في السلة، تنبيه الحالة)
public class StoreHeaderViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Accent { get; set; } = "#226b52";
    public int BagCount { get; set; }
    public bool IsOpen { get; set; }
    public string? Banner { get; set; }
    public string? SearchQuery { get; set; }
}

public class HomeViewModel
{
    public string? Query { get; set; }
    public List<StorefrontInfo> Stores { get; set; } = new();
}

public class StoreHomeViewModel
{
    public StorefrontInfo Store { get; set; } = null!;
    public List<CategoryCount> Categories { get; set; } = new();
    public List<ProductDto> NewArrivals { get; set; } = new();
}

public class CatalogViewModel
{
    public StorefrontInfo Store { get; set; } = null!;
    public List<ProductDto> Products { get; set; } = new();
    public List<CategoryCount> Categories { get; set; } = new();
    public int TotalCount { get; set; }

    // القيم الحالية للفلاتر (عشان نعيد عرضها في الفورم). Category = slug أو "All"
    public string Category { get; set; } = "All";
    public string? Query { get; set; }
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
    public bool InStock { get; set; }
    public string Sort { get; set; } = "new";
}

public class ProductDetailViewModel
{
    public StorefrontInfo Store { get; set; } = null!;
    public ProductDto Product { get; set; } = null!;
    public List<ProductDto> Related { get; set; } = new();
    public bool CanOrder { get; set; }
}

public class CartViewModel
{
    public StorefrontInfo Store { get; set; } = null!;
    public CartSummary Cart { get; set; } = null!;
    public bool CanOrder { get; set; }
    public string? CodeInput { get; set; }
}
