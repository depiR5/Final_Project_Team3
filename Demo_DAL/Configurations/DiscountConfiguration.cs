using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> b)
    {
        b.ToTable("Discounts", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Code).HasMaxLength(40).IsRequired(); b.Property(x=>x.Type).HasMaxLength(20).IsRequired(); b.Property(x=>x.Value).HasPrecision(18,2); b.Property(x=>x.MinSubtotal).HasPrecision(18,2); b.HasAlternateKey(x=>new{x.TenantId,x.Id}); b.HasIndex(x=>new{x.TenantId,x.Code}).IsUnique();
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId);
    }
}
