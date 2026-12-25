using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Infrastructure.Persistence;

public sealed class IdentityModuleDbContext : ModuleDbContext
{
    public const string Schema = "identity";

    public IdentityModuleDbContext(DbContextOptions<IdentityModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<AuthCredentialEntity> AuthCredentials => Set<AuthCredentialEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<RefreshSessionEntity> RefreshSessions => Set<RefreshSessionEntity>();

    public DbSet<OtpCodeEntity> OtpCodes => Set<OtpCodeEntity>();
}
