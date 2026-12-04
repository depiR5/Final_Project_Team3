namespace Demo_DAL.Models;

public class IdempotencyKey
{
    public Guid TenantId { get; set; }
    public string Key { get; set; } = null!;
    public Guid? OrderId { get; set; }
    public string RequestHash { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
}
