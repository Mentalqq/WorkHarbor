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
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.HasOne<AuthCredentialEntity>().WithMany().HasForeignKey(u => u.AuthCredentialId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(u => new { u.AuthCredentialId, u.CreatedAt }).HasDatabaseName("IX_Users_AuthCredentialId_CreatedAt");

        builder.Property(u => u.FullName).HasMaxLength(UserEntity.MaxFullNameLength);
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(u => u.Location, location =>
        {
            location.Property(l => l.CountryCode).HasColumnName("LocationCountryCode").HasMaxLength(2).IsFixedLength().IsRequired();
            location.Property(l => l.City).HasColumnName("LocationCity").HasMaxLength(Location.MaxCityLength).IsRequired();
            location.Property(l => l.Region).HasColumnName("LocationRegion").HasMaxLength(Location.MaxRegionLength);
            location.Property(l => l.Address).HasColumnName("LocationAddress").HasMaxLength(Location.MaxAddressLength).IsRequired();
            location.Property(l => l.Latitude).HasColumnName("LocationLatitude");
            location.Property(l => l.Longitude).HasColumnName("LocationLongitude");
            location.Property(l => l.PostalCode).HasColumnName("LocationPostalCode").HasMaxLength(Location.MaxPostalCodeLength);
            location.Property(l => l.IsAddressPrivate).HasColumnName("LocationIsAddressPrivate");
        });

        builder.Property(u => u.Language).HasMaxLength(SupportedLanguages.MaxCodeLength);
    }
}
