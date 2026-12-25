using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Bookings.Infrastructure.Persistence.Configurations;

public sealed class BookingEntityConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public const string OneJobInProgressIndexName = "ux_bookings_specialist_id_in_progress";

    // BookingStatus.InProgress.
    private const string InProgressFilter = "status = 3 AND " + SoftDeleteFilter.Sql;

    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.HasKey(b => b.Id);

        // No foreign keys: accounts, specialists and catalog services live in other modules.
        builder.Property(b => b.ClientUserId).IsRequired();
        builder.Property(b => b.SpecialistId).IsRequired();
        builder.Property(b => b.SpecialistUserId).IsRequired();
        builder.Property(b => b.CatalogServiceId).IsRequired();
        builder.Property(b => b.ServiceKey).HasMaxLength(100).IsRequired();
        builder.Property(b => b.ServiceName).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Price).HasPrecision(18, BookingEntity.PriceDecimals).IsRequired();
        builder.Property(b => b.CurrencyCode).HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(b => b.Status).HasConversion<int>().IsRequired();
        builder.Property(b => b.StartsAt).IsRequired();
        builder.Property(b => b.EndsAt).IsRequired();
        builder.Property(b => b.TimeZoneId).HasMaxLength(64).IsRequired();
        builder.Property(b => b.City).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Address).HasMaxLength(200).IsRequired();
        builder.Property(b => b.Note).HasMaxLength(BookingEntity.MaxNoteLength);

        builder.HasIndex(b => new { b.ClientUserId, b.Status, b.StartsAt });
        builder.HasIndex(b => new { b.SpecialistUserId, b.Status, b.StartsAt });
        builder.HasIndex(b => new { b.Status, b.ExpiresAt });
        builder.HasIndex(b => b.SpecialistId)
            .IsUnique()
            .HasFilter(InProgressFilter)
            .HasDatabaseName(OneJobInProgressIndexName);
    }
}
