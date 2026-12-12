using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("Roles", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).UseIdentityColumn(); b.Property(x=>x.Name).HasMaxLength(50).IsRequired(); b.Property(x=>x.Description).HasMaxLength(200); b.HasIndex(x=>x.Name).IsUnique();
        
    }
}
