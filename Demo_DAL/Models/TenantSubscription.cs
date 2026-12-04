namespace Demo_DAL.Models;

public class TenantSubscription
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public int PlanId { get; set; }
    public string Status { get; set; } = null!;
    public DateTime PeriodStart { get; set; }
    public DateTime? PeriodEnd { get; set; }
}
