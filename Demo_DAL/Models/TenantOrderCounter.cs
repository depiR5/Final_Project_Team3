namespace Demo_DAL.Models;

public class TenantOrderCounter
{
    public Guid TenantId { get; set; }
    public int LastOrderNumber { get; set; }
}
