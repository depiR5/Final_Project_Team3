using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.ToTable("Categories", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Name).HasMaxLength(100).IsRequired(); b.Property(x=>x.Slug).HasMaxLength(100).IsRequired(); b.HasAlternateKey(x=>new{x.TenantId,x.Id}); b.HasIndex(x=>new{x.TenantId,x.Slug}).IsUnique();
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId);
    }
}
