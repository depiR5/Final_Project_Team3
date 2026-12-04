namespace Demo_DAL.Models;

public class AuditLog
{
    public long Id { get; set; }
    public Guid? TenantId { get; set; }
    public Guid? ActorUserId { get; set; }
    public string Action { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public string? EntityId { get; set; }
    public string Outcome { get; set; } = null!;
    public string? CorrelationId { get; set; }
    public DateTime TimestampUtc { get; set; }
    public string? Metadata { get; set; }
}
