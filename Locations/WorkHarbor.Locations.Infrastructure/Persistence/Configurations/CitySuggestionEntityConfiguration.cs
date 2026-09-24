using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Configurations;

public sealed class CitySuggestionEntityConfiguration : IEntityTypeConfiguration<CitySuggestionEntity>
{
    public void Configure(EntityTypeBuilder<CitySuggestionEntity> builder)
    {
        builder.ToTable("CitySuggestions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.CountryCode).HasMaxLength(2).IsFixedLength().IsRequired();
        builder.Property(s => s.Name).HasMaxLength(CitySuggestionEntity.MaxNameLength).IsRequired();
        builder.Property(s => s.Latitude).IsRequired();
        builder.Property(s => s.Longitude).IsRequired();
        builder.Property(s => s.RequestedByUserId).IsRequired();
    }
}
