namespace Demo_DAL.Models;

public class Address
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid CustomerId { get; set; }
    public string? Label { get; set; }
    public bool IsDefault { get; set; }
    public string City { get; set; } = null!;
    public string? Area { get; set; }
    public string AddressLine { get; set; } = null!;
}
