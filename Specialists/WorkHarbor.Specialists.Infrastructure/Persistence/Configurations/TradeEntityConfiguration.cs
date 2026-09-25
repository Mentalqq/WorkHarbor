using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class TradeEntityConfiguration : IEntityTypeConfiguration<TradeEntity>
{
    public const string UniqueKeyIndexName = "ux_trades_key";

    public void Configure(EntityTypeBuilder<TradeEntity> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Key).HasMaxLength(CatalogValidation.MaxKeyLength).IsRequired();
        builder.Property(t => t.Name).HasMaxLength(CatalogValidation.MaxNameLength).IsRequired();
        builder.Property(t => t.SortOrder).IsRequired();
        builder.Property(t => t.IsEnabled).IsRequired();

        builder.HasIndex(t => t.Key).IsUnique().HasFilter(SoftDeleteFilter.Sql).HasDatabaseName(UniqueKeyIndexName);
    }
}
