using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> b)
    {
        b.ToTable("Permissions", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).UseIdentityColumn(); b.Property(x=>x.PermissionKey).HasMaxLength(80).IsRequired(); b.Property(x=>x.Description).HasMaxLength(200); b.HasIndex(x=>x.PermissionKey).IsUnique();
        
    }
}
