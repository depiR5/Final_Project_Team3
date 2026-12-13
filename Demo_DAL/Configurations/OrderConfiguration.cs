using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Subtotal).HasPrecision(18,2); b.Property(x=>x.DiscountTotal).HasPrecision(18,2); b.Property(x=>x.ShippingTotal).HasPrecision(18,2); b.Property(x=>x.GrandTotal).HasPrecision(18,2); b.Property(x=>x.RowVersion).IsRowVersion(); b.HasAlternateKey(x=>new{x.TenantId,x.Id}); b.HasIndex(x=>new{x.TenantId,x.OrderNumber}).IsUnique(); b.HasIndex(x=>new{x.TenantId,x.CreatedAtUtc}).IsDescending(false,true); b.HasIndex(x=>new{x.TenantId,x.Status,x.CreatedAtUtc}).IsDescending(false,false,true);
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId); b.HasOne<Customer>().WithMany().HasForeignKey(x=>new{x.TenantId,x.CustomerId}).HasPrincipalKey(x=>new{x.TenantId,x.Id}); b.HasOne<Discount>().WithMany().HasForeignKey(x=>new{x.TenantId,x.DiscountId}).HasPrincipalKey(x=>new{x.TenantId,x.Id});
    }
}
