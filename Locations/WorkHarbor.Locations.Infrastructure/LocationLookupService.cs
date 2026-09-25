using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Locations.Infrastructure.Persistence;

namespace WorkHarbor.Locations.Infrastructure;

public sealed class LocationLookupService : ILocationLookup
{
    private readonly LocationsModuleDbContext _db;

    public LocationLookupService(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public Task<LocationLookupResult?> FindCityAsync(Guid cityId, CancellationToken cancellationToken) =>
        (from city in _db.Cities.AsNoTracking()
         join region in _db.Regions.AsNoTracking() on city.RegionId equals region.Id
         join country in _db.Countries.AsNoTracking() on region.CountryId equals country.Id
         where city.Id == cityId
         select new LocationLookupResult(
             city.Id, city.Name, region.Id, region.Name, country.Id, country.Name, country.IsoCode, city.TimeZone, country.CurrencyCode))
        .SingleOrDefaultAsync(cancellationToken);
}
