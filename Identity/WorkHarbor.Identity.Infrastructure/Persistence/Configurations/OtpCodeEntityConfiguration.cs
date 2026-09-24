using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

public sealed class OtpCodeEntityConfiguration : IEntityTypeConfiguration<OtpCodeEntity>
{
    public void Configure(EntityTypeBuilder<OtpCodeEntity> builder)
    {
        builder.ToTable("OtpCodes");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Phone).HasMaxLength(16).IsRequired();
        builder.Property(c => c.Code).HasMaxLength(6).IsRequired();
        // Serves the per-phone rate-limit count and the latest-code lookup.
        builder.HasIndex(c => new { c.Phone, c.CreatedAt }).HasDatabaseName("IX_OtpCodes_Phone_CreatedAt");
    }
}
