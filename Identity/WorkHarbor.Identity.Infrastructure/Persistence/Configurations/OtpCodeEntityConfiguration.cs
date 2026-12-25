using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

public sealed class OtpCodeEntityConfiguration : IEntityTypeConfiguration<OtpCodeEntity>
{
    public void Configure(EntityTypeBuilder<OtpCodeEntity> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Phone).HasMaxLength(16).IsRequired();
        builder.Property(c => c.CodeHash).HasMaxLength(64).IsFixedLength().IsRequired();
        // Serves the per-phone rate-limit count and the latest-code lookup.
        builder.HasIndex(c => new { c.Phone, c.CreatedAt }).HasDatabaseName("ix_otp_codes_phone_created_at");
    }
}
