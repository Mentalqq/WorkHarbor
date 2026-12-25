using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.ValueObjects;
using WorkHarbor.SharedKernel.Languages;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.HasKey(u => u.Id);

        builder.HasOne<AuthCredentialEntity>().WithMany().HasForeignKey(u => u.AuthCredentialId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(u => new { u.AuthCredentialId, u.CreatedAt }).HasDatabaseName("ix_users_auth_credential_id_created_at");

        builder.Property(u => u.FullName).HasMaxLength(UserEntity.MaxFullNameLength);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(u => u.Location, location =>
        {
            location.Property(l => l.CountryCode).HasMaxLength(2).IsFixedLength().IsRequired();
            location.Property(l => l.City).HasMaxLength(Location.MaxCityLength).IsRequired();
            location.Property(l => l.Region).HasMaxLength(Location.MaxRegionLength);
            location.Property(l => l.Address).HasMaxLength(Location.MaxAddressLength).IsRequired();
            location.Property(l => l.PostalCode).HasMaxLength(Location.MaxPostalCodeLength);
        });

        builder.Property(u => u.Language).HasMaxLength(SupportedLanguages.MaxCodeLength);
        builder.Property(u => u.ExternalPhotoUrl).HasMaxLength(UserEntity.MaxExternalPhotoUrlLength);
    }
}
