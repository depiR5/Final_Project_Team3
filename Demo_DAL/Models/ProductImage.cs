namespace Demo_DAL.Models;

public class ProductImage
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ProductId { get; set; }
    public string ObjectKey { get; set; } = null!;
    public string? AltText { get; set; }
    public int SortOrder { get; set; }
}
