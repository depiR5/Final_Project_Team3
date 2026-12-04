using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> b)
    {
        b.ToTable("RolePermissions", "dbo");
        b.HasKey(x => new { x.RoleId, x.PermissionId });
        
        b.HasOne<Role>().WithMany().HasForeignKey(x=>x.RoleId); b.HasOne<Permission>().WithMany().HasForeignKey(x=>x.PermissionId);
    }
}
