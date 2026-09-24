using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

public sealed class AuthCredentialEntityConfiguration : IEntityTypeConfiguration<AuthCredentialEntity>
{
    public const string UniqueIdentityIndexName = "UX_AuthCredentials_Provider_ExternalSubject";

    public void Configure(EntityTypeBuilder<AuthCredentialEntity> builder)
    {
        builder.ToTable("AuthCredentials");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Provider).IsRequired();
        builder.Property(c => c.ExternalSubject).HasMaxLength(255).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254);
        builder.Property(c => c.Phone).HasMaxLength(16);

        // Filtered: a soft-deleted credential must not block the same identity from registering again.
        builder.HasIndex(c => new { c.Provider, c.ExternalSubject })
            .IsUnique()
            .HasFilter("[DeletedAt] IS NULL")
            .HasDatabaseName(UniqueIdentityIndexName);
    }
}
