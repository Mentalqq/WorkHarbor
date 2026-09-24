namespace WorkHarbor.Locations.Application;

public interface ILocationsUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
