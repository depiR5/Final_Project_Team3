using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> b)
    {
        b.ToTable("NotificationLogs", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).UseIdentityColumn(); b.Property(x=>x.Channel).HasMaxLength(20).IsRequired(); b.Property(x=>x.Template).HasMaxLength(80).IsRequired(); b.Property(x=>x.Status).HasMaxLength(20).HasDefaultValue("Pending"); b.Property(x=>x.LastError).HasMaxLength(500); b.Property(x=>x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId);
    }
}
