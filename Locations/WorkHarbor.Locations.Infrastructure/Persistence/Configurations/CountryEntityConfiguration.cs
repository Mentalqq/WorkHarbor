using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Configurations;

public sealed class CountryEntityConfiguration : IEntityTypeConfiguration<CountryEntity>
{
    public void Configure(EntityTypeBuilder<CountryEntity> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.IsoCode).HasMaxLength(2).IsFixedLength().IsRequired();
        builder.Property(c => c.Name).HasMaxLength(CountryEntity.MaxNameLength).IsRequired();
        builder.Property(c => c.DialCode).HasMaxLength(CountryEntity.MaxDialCodeLength).IsRequired();
        builder.Property(c => c.CurrencyCode).HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(c => c.Latitude).IsRequired();
        builder.Property(c => c.Longitude).IsRequired();
        builder.Property(c => c.DefaultZoom).IsRequired();
        builder.Property(c => c.IsEnabled).IsRequired();

        builder.HasIndex(c => c.IsoCode).IsUnique().HasDatabaseName("ux_countries_iso_code");
    }
}
