using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("OrderItems", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.UnitPrice).HasPrecision(18,2); b.Property(x=>x.LineTotal).HasPrecision(18,2); b.HasIndex(x=>new{x.TenantId,x.OrderId});
        b.HasOne<Order>().WithMany().HasForeignKey(x=>new{x.TenantId,x.OrderId}).HasPrincipalKey(x=>new{x.TenantId,x.Id}); b.HasOne<Product>().WithMany().HasForeignKey(x=>new{x.TenantId,x.ProductId}).HasPrincipalKey(x=>new{x.TenantId,x.Id});
    }
}
