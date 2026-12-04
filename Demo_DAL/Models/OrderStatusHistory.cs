namespace Demo_DAL.Models;

public class OrderStatusHistory
{
    public long Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid OrderId { get; set; }
    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = null!;
    public Guid? ChangedByUserId { get; set; }
    public DateTime ChangedAtUtc { get; set; }
    public string? Note { get; set; }
}
