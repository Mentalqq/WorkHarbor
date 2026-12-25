using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class SpecialistServiceEntityConfiguration : IEntityTypeConfiguration<SpecialistServiceEntity>
{
    public const string UniqueServiceIndexName = "ux_specialist_services_specialist_profile_id_catalog_service_id";

    public void Configure(EntityTypeBuilder<SpecialistServiceEntity> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasOne<SpecialistProfileEntity>().WithMany().HasForeignKey(s => s.SpecialistProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<CatalogServiceEntity>().WithMany().HasForeignKey(s => s.CatalogServiceId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(s => s.Price).HasPrecision(18, SpecialistServiceEntity.PriceDecimals).IsRequired();

        builder.HasIndex(s => new { s.SpecialistProfileId, s.CatalogServiceId })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueServiceIndexName);
    }
}
