using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class CatalogServiceEntityConfiguration : IEntityTypeConfiguration<CatalogServiceEntity>
{
    public const string UniqueKeyIndexName = "ux_catalog_services_key";

    public void Configure(EntityTypeBuilder<CatalogServiceEntity> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasOne<TradeEntity>().WithMany().HasForeignKey(s => s.TradeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(s => s.Key).HasMaxLength(CatalogValidation.MaxKeyLength).IsRequired();
        builder.Property(s => s.Name).HasMaxLength(CatalogValidation.MaxNameLength).IsRequired();
        builder.Property(s => s.SortOrder).IsRequired();
        builder.Property(s => s.IsEnabled).IsRequired();

        builder.HasIndex(s => s.Key).IsUnique().HasFilter(SoftDeleteFilter.Sql).HasDatabaseName(UniqueKeyIndexName);
    }
}
