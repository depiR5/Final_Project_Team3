using Demo_DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DAL.Configurations;

public class StoreSettingConfiguration : IEntityTypeConfiguration<StoreSetting>
{
    public void Configure(EntityTypeBuilder<StoreSetting> b)
    {
        b.ToTable("StoreSettings", "dbo");
        b.HasKey(x => x.TenantId);
        b.Property(x=>x.Category).HasMaxLength(50); b.Property(x=>x.City).HasMaxLength(50); b.Property(x=>x.Currency).HasColumnType("char(3)").HasDefaultValue("EGP"); b.Property(x=>x.DefaultLocale).HasMaxLength(10).HasDefaultValue("ar-EG"); b.Property(x=>x.ShippingFlatFee).HasPrecision(18,2).HasDefaultValue(0m); b.Property(x=>x.ThemeJson).HasColumnType("nvarchar(max)");
        b.HasOne<Tenant>().WithOne().HasForeignKey<StoreSetting>(x=>x.TenantId);
    }
}
