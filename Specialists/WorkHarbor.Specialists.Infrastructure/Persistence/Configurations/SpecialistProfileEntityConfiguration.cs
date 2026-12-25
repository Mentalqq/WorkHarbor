using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class SpecialistProfileEntityConfiguration : IEntityTypeConfiguration<SpecialistProfileEntity>
{
    public const string UniqueUserIndexName = "ux_specialist_profiles_user_id";

    public void Configure(EntityTypeBuilder<SpecialistProfileEntity> builder)
    {
        builder.HasKey(p => p.Id);

        // No foreign keys: UserId and CityId belong to other modules' schemas.
        builder.Property(p => p.UserId).IsRequired();
        builder.Property(p => p.CityId).IsRequired();
        builder.Property(p => p.TimeZoneId).HasMaxLength(SpecialistProfileEntity.MaxTimeZoneIdLength).IsRequired();
        builder.Property(p => p.Status).HasConversion<int>().IsRequired();
        builder.Property(p => p.IsHidden).IsRequired();
        builder.Property(p => p.Bio).HasMaxLength(SpecialistProfileEntity.MaxBioLength);

        // Filtered: a soft-deleted profile must not block the same account from creating a new one.
        builder.HasIndex(p => p.UserId)
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueUserIndexName);

        builder.HasIndex(p => new { p.CityId, p.Status }).HasDatabaseName("ix_specialist_profiles_city_id_status");
    }
}
