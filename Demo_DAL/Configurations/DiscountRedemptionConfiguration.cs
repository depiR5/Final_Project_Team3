using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class DiscountRedemptionConfiguration : IEntityTypeConfiguration<DiscountRedemption>
{
    public void Configure(EntityTypeBuilder<DiscountRedemption> b)
    {
        b.ToTable("DiscountRedemptions", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.RedeemedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.HasIndex(x=>new{x.TenantId,x.OrderId}).IsUnique();
        b.HasOne<Discount>().WithMany().HasForeignKey(x=>new{x.TenantId,x.DiscountId}).HasPrincipalKey(x=>new{x.TenantId,x.Id}); b.HasOne<Order>().WithMany().HasForeignKey(x=>new{x.TenantId,x.OrderId}).HasPrincipalKey(x=>new{x.TenantId,x.Id}); b.HasOne<Customer>().WithMany().HasForeignKey(x=>new{x.TenantId,x.CustomerId}).HasPrincipalKey(x=>new{x.TenantId,x.Id});
    }
}
