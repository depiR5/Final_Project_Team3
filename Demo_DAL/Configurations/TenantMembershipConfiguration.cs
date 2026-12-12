using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class TenantMembershipConfiguration : IEntityTypeConfiguration<TenantMembership>
{
    public void Configure(EntityTypeBuilder<TenantMembership> b)
    {
        b.ToTable("TenantMemberships", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Status).HasMaxLength(20).HasDefaultValue("Active"); b.Property(x=>x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.HasIndex(x=>new{x.TenantId,x.UserId}).IsUnique(); b.HasIndex(x=>new{x.UserId,x.Status});
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId); b.HasOne<User>().WithMany().HasForeignKey(x=>x.UserId); b.HasOne<Role>().WithMany().HasForeignKey(x=>x.RoleId);
    }
}
