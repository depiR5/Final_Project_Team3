using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("Customers", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.FullName).HasMaxLength(150).IsRequired(); b.Property(x=>x.Email).HasMaxLength(256); b.Property(x=>x.Phone).HasMaxLength(30).IsRequired(); b.HasAlternateKey(x=>new{x.TenantId,x.Id}); b.HasIndex(x=>new{x.TenantId,x.Phone}).IsUnique(); b.HasIndex(x=>new{x.TenantId,x.FullName});
        b.HasOne<Tenant>().WithMany().HasForeignKey(x=>x.TenantId);
        // Account link: one Customer per (store, account). Guests (UserId null) are not constrained.
        b.HasOne<User>().WithMany().HasForeignKey(x=>x.UserId);
        b.HasIndex(x=>new{x.TenantId,x.UserId}).IsUnique().HasFilter("[UserId] IS NOT NULL");
    }
}
