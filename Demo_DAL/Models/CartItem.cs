namespace Demo_DAL.Models;

public class CartItem
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    // السعر وقت الإضافة، عشان نعرض تنبيه "السعر اتغير"
    public decimal PriceWhenAdded { get; set; }
    public DateTime AddedAtUtc { get; set; }
}
