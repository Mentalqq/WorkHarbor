using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Configurations;

public sealed class RegionEntityConfiguration : IEntityTypeConfiguration<RegionEntity>
{
    public void Configure(EntityTypeBuilder<RegionEntity> builder)
    {
        builder.ToTable("Regions");
        builder.HasKey(r => r.Id);

        builder.HasOne<CountryEntity>().WithMany().HasForeignKey(r => r.CountryId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(r => r.Name).HasMaxLength(RegionEntity.MaxNameLength).IsRequired();

        builder.HasIndex(r => new { r.CountryId, r.Name }).HasDatabaseName("IX_Regions_CountryId_Name");
    }
}
