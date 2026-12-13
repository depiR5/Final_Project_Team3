namespace Demo_DAL.Models;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string Status { get; set; } = null!;
    public bool IsPublished { get; set; }
    public int? PlanId { get; set; }
    public string? SuspensionReason { get; set; }

    /// <summary>Onboarding / admin-review state: Draft, Pending review, Needs info, Approved, Rejected.</summary>
    public string ReviewStatus { get; set; } = "Draft";
    public string? ReviewNote { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
