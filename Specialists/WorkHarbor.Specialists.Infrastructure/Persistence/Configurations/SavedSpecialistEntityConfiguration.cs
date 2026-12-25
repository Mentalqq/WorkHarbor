using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class SavedSpecialistEntityConfiguration : IEntityTypeConfiguration<SavedSpecialistEntity>
{
    public const string UniquePairIndexName = "ux_saved_specialists_user_id_specialist_profile_id";

    public void Configure(EntityTypeBuilder<SavedSpecialistEntity> builder)
    {
        builder.HasKey(s => s.Id);

        // No foreign key for UserId: the account belongs to another module's schema.
        builder.Property(s => s.UserId).IsRequired();
        builder.HasOne<SpecialistProfileEntity>().WithMany().HasForeignKey(s => s.SpecialistProfileId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(s => new { s.UserId, s.SpecialistProfileId })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniquePairIndexName);

        builder.HasIndex(s => new { s.UserId, s.CreatedAt })
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName("ix_saved_specialists_user_id_created_at");
    }
}
