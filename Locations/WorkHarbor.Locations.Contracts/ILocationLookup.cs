namespace WorkHarbor.Locations.Contracts;

public interface ILocationLookup
{
    Task<LocationLookupResult?> FindCityAsync(Guid cityId, CancellationToken cancellationToken);
}
