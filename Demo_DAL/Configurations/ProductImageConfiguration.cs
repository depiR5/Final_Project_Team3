using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> b)
    {
        b.ToTable("ProductImages", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.ObjectKey).HasMaxLength(300).IsRequired(); b.Property(x=>x.AltText).HasMaxLength(200); b.HasIndex(x=>new{x.TenantId,x.ProductId,x.SortOrder});
        b.HasOne<Product>().WithMany().HasForeignKey(x=>new{x.TenantId,x.ProductId}).HasPrincipalKey(x=>new{x.TenantId,x.Id});
    }
}
