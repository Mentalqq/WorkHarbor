using Microsoft.EntityFrameworkCore;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.SharedKernel.Persistence;

public abstract class ModuleDbContext : DbContext
{
    private readonly IClock _clock;
    private readonly string _schema;

    protected ModuleDbContext(DbContextOptions options, IClock clock, string schema)
        : base(options)
    {
        _clock = clock;
        _schema = schema;
    }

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
        modelBuilder.HasDefaultSchema(_schema);
        // The module's assembly, where its configurations live, not this one.
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        modelBuilder.ApplyBaseEntityConventions();
    }
}
