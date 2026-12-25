using WorkHarbor.Locations.Application;

namespace WorkHarbor.Locations.Infrastructure.Persistence;

public sealed class LocationsUnitOfWork : ILocationsUnitOfWork
{
    private readonly LocationsModuleDbContext _db;

    public LocationsUnitOfWork(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => _db.SaveChangesAsync(cancellationToken);
}
