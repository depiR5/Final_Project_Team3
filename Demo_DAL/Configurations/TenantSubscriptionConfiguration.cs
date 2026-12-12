using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class TenantSubscriptionConfiguration : IEntityTypeConfiguration<TenantSubscription>
{
    public void Configure(EntityTypeBuilder<TenantSubscription> b)
    {
        b.ToTable("TenantSubscriptions", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Status).HasMaxLength(20).HasDefaultValue("Active");
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId); b.HasOne<Plan>().WithMany().HasForeignKey(x=>x.PlanId);
    }
}
