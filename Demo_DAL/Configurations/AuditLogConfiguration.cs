using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("AuditLogs", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).UseIdentityColumn(); b.Property(x=>x.Action).HasMaxLength(100).IsRequired(); b.Property(x=>x.EntityType).HasMaxLength(100).IsRequired(); b.Property(x=>x.EntityId).HasMaxLength(100); b.Property(x=>x.Outcome).HasMaxLength(20).HasDefaultValue("Success"); b.Property(x=>x.CorrelationId).HasMaxLength(100); b.Property(x=>x.TimestampUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.Property(x=>x.Metadata).HasColumnType("nvarchar(max)"); b.HasIndex(x=>new{x.TenantId,x.TimestampUtc}).IsDescending(false,true);
        
    }
}
