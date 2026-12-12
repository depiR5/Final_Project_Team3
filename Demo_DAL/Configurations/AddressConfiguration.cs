using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> b)
    {
        b.ToTable("Addresses", "dbo");
        b.HasKey(x => x.Id);
        b.Property(x=>x.Id).HasDefaultValueSql("NEWSEQUENTIALID()"); b.Property(x=>x.Label).HasMaxLength(50); b.Property(x=>x.IsDefault).HasDefaultValue(false); b.Property(x=>x.City).HasMaxLength(100).IsRequired(); b.Property(x=>x.Area).HasMaxLength(100); b.Property(x=>x.AddressLine).HasMaxLength(300).IsRequired();
        // At most one default address per customer
        b.HasIndex(x=>new{x.TenantId,x.CustomerId}).IsUnique().HasFilter("[IsDefault] = 1").HasDatabaseName("UX_Addresses_OneDefault");
        b.HasOne<Customer>().WithMany().HasForeignKey(x=>new{x.TenantId,x.CustomerId}).HasPrincipalKey(x=>new{x.TenantId,x.Id});
    }
}
