namespace Demo_BLL.Models;

// مين صاحب السلة: زبون مسجل (Customers.Id في المتجر ده) أو ضيف (GuestToken)
public record CartOwner(Guid? CustomerId, string? GuestToken)
{
    public bool IsGuest => CustomerId == null;
}

public class CartLineDto
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int Stock { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;

    // لو السعر اتغير من وقت الإضافة
    public decimal? PreviousPrice { get; set; }
    public bool PriceChanged => PreviousPrice.HasValue;
    public bool ExceedsStock => Quantity > Stock;
}

public class CartSummary
{
    public Guid CartId { get; set; }
    public Guid TenantId { get; set; }
    public string StoreSlug { get; set; } = string.Empty;
    public List<CartLineDto> Lines { get; set; } = new();
    public int ItemCount => Lines.Sum(l => l.Quantity);

    public decimal Subtotal { get; set; }
    public string? RequestedCode { get; set; }       // اللي الزبون كتبه (حتى لو غلط)
    public Guid? DiscountId { get; set; }            // الخصم المطبّق فعلًا (لو صالح)
    public string? DiscountCode { get; set; }
    public decimal Discount { get; set; }
    public string? CodeMessage { get; set; }         // سبب رفض الكود
    public decimal TotalBeforeDelivery => Subtotal - Discount;
    public bool HasPriceChanges => Lines.Any(l => l.PriceChanged);
    public bool HasStockProblem => Lines.Any(l => l.ExceedsStock);
}

// اللي بيتسلم لطلعت للـ checkout. الأرقام متوافقة مع Orders: GrandTotal = Subtotal - DiscountTotal + ShippingTotal
public class CheckoutHandoff
{
    public Guid CartId { get; set; }
    public Guid TenantId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreSlug { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }            // null = شراء كضيف
    public string? GuestToken { get; set; }
    public bool AllowGuestCheckout { get; set; }
    public string Currency { get; set; } = "EGP";
    public decimal ShippingFlatFee { get; set; }     // من StoreSettings (طلعت يقرر يستخدمه ولا يحسب حسب المنطقة)

    public List<CheckoutLine> Lines { get; set; } = new();
    public decimal Subtotal { get; set; }
    public Guid? DiscountId { get; set; }            // للـ Orders.DiscountId و DiscountRedemptions
    public string? DiscountCode { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalBeforeDelivery { get; set; }
}

public record CheckoutLine(Guid ProductId, string Sku, string Name, decimal UnitPrice, int Quantity)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

public record CartResult(bool Success, string? Message = null)
{
    public static CartResult Ok(string? msg = null) => new(true, msg);
    public static CartResult Fail(string msg) => new(false, msg);
}
