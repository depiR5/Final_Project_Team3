using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.SKU).HasMaxLength(60).IsRequired(); b.Property(x=>x.Name).HasMaxLength(200).IsRequired(); b.Property(x=>x.Slug).HasMaxLength(200).IsRequired(); b.Property(x=>x.Price).HasPrecision(18,2); b.Property(x=>x.Currency).HasColumnType("char(3)").HasDefaultValue("EGP"); b.Property(x=>x.RowVersion).IsRowVersion(); b.HasAlternateKey(x=>new{x.TenantId,x.Id}); b.HasIndex(x=>new{x.TenantId,x.SKU}).IsUnique(); b.HasIndex(x=>new{x.TenantId,x.Slug}).IsUnique(); b.HasIndex(x=>new{x.TenantId,x.Status,x.CategoryId});
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId); b.HasOne<Category>().WithMany().HasForeignKey(x=>new{x.TenantId,x.CategoryId}).HasPrincipalKey(x=>new{x.TenantId,x.Id});
    }
}
