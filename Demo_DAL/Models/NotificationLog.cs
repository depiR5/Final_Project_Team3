namespace Demo_DAL.Models;

public class NotificationLog
{
    public long Id { get; set; }
    public Guid TenantId { get; set; }
    public string Channel { get; set; } = null!;
    public string Template { get; set; } = null!;
    public string Status { get; set; } = null!;
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
