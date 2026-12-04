namespace Demo_DAL.Models;

public class Customer
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = null!;
    public string? Email { get; set; }
    public string Phone { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
}
