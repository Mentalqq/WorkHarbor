using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

public sealed class AuthCredentialEntityConfiguration : IEntityTypeConfiguration<AuthCredentialEntity>
{
    public const string UniqueIdentityIndexName = "ux_auth_credentials_provider_external_subject";

    public void Configure(EntityTypeBuilder<AuthCredentialEntity> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Provider).IsRequired();
        builder.Property(c => c.ExternalSubject).HasMaxLength(255).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254);
        builder.Property(c => c.Phone).HasMaxLength(16);

        // Filtered: a soft-deleted credential must not block the same identity from registering again.
        builder.HasIndex(c => new { c.Provider, c.ExternalSubject })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueIdentityIndexName);
    }
}
