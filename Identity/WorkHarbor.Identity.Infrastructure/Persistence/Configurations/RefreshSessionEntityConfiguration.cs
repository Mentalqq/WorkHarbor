using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

public sealed class RefreshSessionEntityConfiguration : IEntityTypeConfiguration<RefreshSessionEntity>
{
    public const string UniqueTokenHashIndexName = "ux_refresh_sessions_token_hash";

    public void Configure(EntityTypeBuilder<RefreshSessionEntity> builder)
    {
        builder.HasKey(s => s.Id);

        builder.HasOne<UserEntity>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AuthCredentialEntity>().WithMany().HasForeignKey(s => s.AuthCredentialId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.TokenHash).HasMaxLength(64).IsFixedLength().IsRequired();
        // Unfiltered on purpose: revoked rows keep their hash so a replayed token is recognised, not treated as unknown.
        builder.HasIndex(s => s.TokenHash).IsUnique().HasDatabaseName(UniqueTokenHashIndexName);
        builder.HasIndex(s => s.FamilyId).HasDatabaseName("ix_refresh_sessions_family_id");
    }
}
