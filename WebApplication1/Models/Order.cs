using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Localy.Mvc.Models;

public class Order
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public int OrderNumber { get; set; }

    public Guid CustomerId { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    [Required]
    [MaxLength(30)]
    public string PaymentMethod { get; set; } = "CashOnDelivery";

    [Required]
    [MaxLength(20)]
    public string PaymentStatus { get; set; } = "Unpaid";

    public Guid? DiscountId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GrandTotal { get; set; }

    [Required]
    [MaxLength(150)]
    public string CustomerNameSnapshot { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string CustomerPhoneSnapshot { get; set; } = string.Empty;

    [MaxLength(256)]
    public string? CustomerEmailSnapshot { get; set; }

    [Required]
    [MaxLength(100)]
    public string ShipCity { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ShipArea { get; set; }

    [Required]
    [MaxLength(300)]
    public string ShipAddressLine { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }

    public List<OrderItem> Items { get; set; } = new();
    public List<OrderStatusHistory> History { get; set; } = new();
}

public class OrderItem
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid OrderId { get; set; }

    public Guid? ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ProductNameSnapshot { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string SKUSnapshot { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }
}

public class OrderStatusHistory
{
    public long Id { get; set; }

    public Guid TenantId { get; set; }

    public Guid OrderId { get; set; }

    [MaxLength(20)]
    public string? FromStatus { get; set; }

    [Required]
    [MaxLength(20)]
    public string ToStatus { get; set; } = string.Empty;

    public Guid? ChangedByUserId { get; set; }

    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(300)]
    public string? Note { get; set; }
}