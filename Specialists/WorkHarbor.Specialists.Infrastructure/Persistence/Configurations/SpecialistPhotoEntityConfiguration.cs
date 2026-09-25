using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class SpecialistPhotoEntityConfiguration : IEntityTypeConfiguration<SpecialistPhotoEntity>
{
    public const string UniqueFileIndexName = "ux_specialist_photos_specialist_profile_id_file_id";

    public void Configure(EntityTypeBuilder<SpecialistPhotoEntity> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasOne<SpecialistProfileEntity>().WithMany().HasForeignKey(p => p.SpecialistProfileId).OnDelete(DeleteBehavior.Restrict);
        // FileId has no foreign key: the file lives in the Files module.
        builder.Property(p => p.FileId).IsRequired();
        builder.Property(p => p.Position).IsRequired();

        builder.HasIndex(p => new { p.SpecialistProfileId, p.FileId })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueFileIndexName);
    }
}
