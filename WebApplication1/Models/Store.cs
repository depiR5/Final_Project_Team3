using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Localy.Mvc.Models;

public class Tenant
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(63)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Draft";

    public bool IsPublished { get; set; }

    public int? PlanId { get; set; }

    [MaxLength(500)]
    public string? SuspensionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}

public class StoreSettings
{
    [Key]
    public Guid TenantId { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(300)]
    public string? LogoObjectKey { get; set; }

    [MaxLength(256)]
    public string? ContactEmail { get; set; }

    [MaxLength(30)]
    public string? ContactPhone { get; set; }

    [MaxLength(3)]
    public string Currency { get; set; } = "EGP";

    [MaxLength(10)]
    public string DefaultLocale { get; set; } = "ar-EG";

    public string? ThemeJson { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ShippingFlatFee { get; set; }

    public bool AllowGuestCheckout { get; set; } = true;

    public DateTime? UpdatedAtUtc { get; set; }
}