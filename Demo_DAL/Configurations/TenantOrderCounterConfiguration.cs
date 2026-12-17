using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class TenantOrderCounterConfiguration : IEntityTypeConfiguration<TenantOrderCounter>
{
    public void Configure(EntityTypeBuilder<TenantOrderCounter> b)
    {
        b.ToTable("TenantOrderCounters", "dbo");
        b.HasKey(x => x.TenantId);
        b.Property(x=>x.LastOrderNumber).HasDefaultValue(0);
        b.HasOne<Tenant>().WithOne().HasForeignKey<TenantOrderCounter>(x=>x.TenantId);
    }
}
