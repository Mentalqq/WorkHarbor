using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Configurations;

public sealed class CityEntityConfiguration : IEntityTypeConfiguration<CityEntity>
{
    public void Configure(EntityTypeBuilder<CityEntity> builder)
    {
        builder.ToTable("Cities");
        builder.HasKey(c => c.Id);

        builder.HasOne<RegionEntity>().WithMany().HasForeignKey(c => c.RegionId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(c => c.Name).HasMaxLength(CityEntity.MaxNameLength).IsRequired();
        builder.Property(c => c.TimeZone).HasMaxLength(CityEntity.MaxTimeZoneLength).IsRequired();
        builder.Property(c => c.Latitude).IsRequired();
        builder.Property(c => c.Longitude).IsRequired();

        builder.HasIndex(c => new { c.RegionId, c.Name }).HasDatabaseName("IX_Cities_RegionId_Name");
    }
}
