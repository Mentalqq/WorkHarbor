using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Infrastructure.Persistence;

public sealed class IdentityModuleDbContext : DbContext
{
    public const string Schema = "identity";

    private readonly IClock _clock;

    public IdentityModuleDbContext(DbContextOptions<IdentityModuleDbContext> options, IClock clock)
        : base(options)
    {
        _clock = clock;
    }

    public DbSet<AuthCredentialEntity> AuthCredentials => Set<AuthCredentialEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DbSet<RefreshSessionEntity> RefreshSessions => Set<RefreshSessionEntity>();

    public DbSet<OtpCodeEntity> OtpCodes => Set<OtpCodeEntity>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ChangeTracker.StampBaseEntities(_clock.UtcNow);
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ChangeTracker.StampBaseEntities(_clock.UtcNow);
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.ApplyBaseEntityConventions();
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.UseUtcDateTimes();
}
