namespace Demo_DAL.Models;

// سلة واحدة لكل (متجر + زبون) أو (متجر + ضيف). الجدول dbo.Carts (انظر Cart_Tables.sql)
public class Cart
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? CustomerId { get; set; }      // null = ضيف
    public string? GuestToken { get; set; }    // توكن الضيف (cookie)
    public string? DiscountCode { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
