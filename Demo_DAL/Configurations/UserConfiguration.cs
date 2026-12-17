using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("Users", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Email).HasMaxLength(256).IsRequired(); b.Property(x=>x.PasswordHash).HasMaxLength(500).IsRequired(); b.Property(x=>x.FullName).HasMaxLength(150).IsRequired(); b.Property(x=>x.Phone).HasMaxLength(30); b.Property(x=>x.Status).HasMaxLength(20).HasDefaultValue("Active"); b.Property(x=>x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()"); b.HasIndex(x=>x.Email).IsUnique();
        
    }
}
