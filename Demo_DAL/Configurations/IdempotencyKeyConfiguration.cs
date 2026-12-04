using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class IdempotencyKeyConfiguration : IEntityTypeConfiguration<IdempotencyKey>
{
    public void Configure(EntityTypeBuilder<IdempotencyKey> b)
    {
        b.ToTable("IdempotencyKeys", "dbo");
        b.HasKey(x => new { x.TenantId, x.Key });
        b.Property(x=>x.Key).HasMaxLength(100).IsRequired(); b.Property(x=>x.RequestHash).HasColumnType("char(64)").IsRequired(); b.Property(x=>x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId);
    }
}
