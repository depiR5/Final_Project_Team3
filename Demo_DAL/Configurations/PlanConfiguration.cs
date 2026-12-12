using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> b)
    {
        b.ToTable("Plans", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).UseIdentityColumn(); b.Property(x=>x.Code).HasMaxLength(30).IsRequired(); b.Property(x=>x.Name).HasMaxLength(100).IsRequired(); b.Property(x=>x.MonthlyPrice).HasPrecision(18,2).HasDefaultValue(0m); b.Property(x=>x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.HasIndex(x=>x.Code).IsUnique();
        
    }
}
