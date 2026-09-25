using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class SpecialistTradeEntityConfiguration : IEntityTypeConfiguration<SpecialistTradeEntity>
{
    public const string UniqueTradeIndexName = "ux_specialist_trades_specialist_profile_id_trade_id";

    public void Configure(EntityTypeBuilder<SpecialistTradeEntity> builder)
    {
        builder.HasKey(t => t.Id);

        builder.HasOne<SpecialistProfileEntity>().WithMany().HasForeignKey(t => t.SpecialistProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TradeEntity>().WithMany().HasForeignKey(t => t.TradeId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.SpecialistProfileId, t.TradeId })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueTradeIndexName);
    }
}
