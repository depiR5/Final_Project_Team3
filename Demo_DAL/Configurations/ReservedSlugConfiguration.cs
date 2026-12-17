using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class ReservedSlugConfiguration : IEntityTypeConfiguration<ReservedSlug>
{
    public void Configure(EntityTypeBuilder<ReservedSlug> b)
    {
        b.ToTable("ReservedSlugs", "dbo");
        b.HasKey(x => x.Slug);
        b.Property(x=>x.Slug).HasMaxLength(63).IsRequired();
        
    }
}
