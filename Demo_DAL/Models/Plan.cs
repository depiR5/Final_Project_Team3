namespace Demo_DAL.Models;

public class Plan
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal MonthlyPrice { get; set; }
    public int? MaxProducts { get; set; }
    public int? MaxStaff { get; set; }
    public int? MaxOrdersPerMonth { get; set; }
    public bool AllowCustomDomain { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
