namespace Demo_DAL.Models;

public class Order
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public int OrderNumber { get; set; }
    public Guid CustomerId { get; set; }
    public string Status { get; set; } = null!;
    public string PaymentMethod { get; set; } = null!;
    public string PaymentStatus { get; set; } = null!;
    public Guid? DiscountId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal ShippingTotal { get; set; }
    public decimal GrandTotal { get; set; }
    public string CustomerNameSnapshot { get; set; } = null!;
    public string CustomerPhoneSnapshot { get; set; } = null!;
    public string? CustomerEmailSnapshot { get; set; }
    public string ShipCity { get; set; } = null!;
    public string? ShipArea { get; set; }
    public string ShipAddressLine { get; set; } = null!;
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
