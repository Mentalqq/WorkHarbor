using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Files.Domain.Entities;

namespace WorkHarbor.Files.Infrastructure.Persistence.Configurations;

public sealed class PublicPhotoEntityConfiguration : IEntityTypeConfiguration<PublicPhotoEntity>
{
    public const int MaxContentTypeLength = 32;

    public void Configure(EntityTypeBuilder<PublicPhotoEntity> builder)
    {
        builder.HasKey(p => p.Id);

        // No foreign key: OwnerUserId belongs to the Identity schema.
        builder.Property(p => p.OwnerUserId).IsRequired();
        builder.Property(p => p.Purpose).HasConversion<int>().IsRequired();
        builder.Property(p => p.ContentType).HasMaxLength(MaxContentTypeLength).IsRequired();
        builder.Property(p => p.Size).IsRequired();
        builder.Property(p => p.Content).IsRequired();
        builder.Property(p => p.Thumbnail).IsRequired();
        builder.Property(p => p.IsAttached).IsRequired();

        builder.HasIndex(p => new { p.IsAttached, p.CreatedAt }).HasDatabaseName("ix_public_photos_is_attached_created_at");
    }
}
