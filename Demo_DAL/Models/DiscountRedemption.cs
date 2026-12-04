namespace Demo_DAL.Models;

public class DiscountRedemption
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid DiscountId { get; set; }
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime RedeemedAtUtc { get; set; }
}
