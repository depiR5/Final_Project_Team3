using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistory> b)
    {
        b.ToTable("OrderStatusHistory", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).UseIdentityColumn(); b.Property(x=>x.FromStatus).HasMaxLength(20); b.Property(x=>x.ToStatus).HasMaxLength(20).IsRequired(); b.Property(x=>x.ChangedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.Property(x=>x.Note).HasMaxLength(300); b.HasIndex(x=>new{x.TenantId,x.OrderId,x.ChangedAtUtc});
        b.HasOne<Order>().WithMany().HasForeignKey(x=>new{x.TenantId,x.OrderId}).HasPrincipalKey(x=>new{x.TenantId,x.Id}); b.HasOne<User>().WithMany().HasForeignKey(x=>x.ChangedByUserId);
    }
}
