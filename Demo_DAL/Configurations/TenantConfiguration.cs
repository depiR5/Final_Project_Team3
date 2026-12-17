using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> b)
    {
        b.ToTable("Tenants", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Name).HasMaxLength(150).IsRequired(); b.Property(x=>x.Slug).HasMaxLength(63).IsRequired(); b.Property(x=>x.Status).HasMaxLength(20).HasDefaultValue("Draft"); b.Property(x=>x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.HasIndex(x=>x.Slug).IsUnique(); b.Property(x=>x.ReviewStatus).HasMaxLength(20).IsRequired().HasDefaultValue("Draft"); b.Property(x=>x.ReviewNote).HasMaxLength(500);
        b.HasOne<Plan>().WithMany().HasForeignKey(x=>x.PlanId).OnDelete(DeleteBehavior.NoAction);
    }
}
