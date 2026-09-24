using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Repositories;

public sealed class CityCandidateRepository : ICityCandidateRepository
{
    private readonly LocationsModuleDbContext _db;

    public CityCandidateRepository(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CityCandidate>> FindInBoxAsync(
        string countryCode, GeoBoundingBox box, CancellationToken cancellationToken) =>
        await (from city in _db.Cities.AsNoTracking()
               join region in _db.Regions.AsNoTracking() on city.RegionId equals region.Id
               join country in _db.Countries.AsNoTracking() on region.CountryId equals country.Id
               where country.IsoCode == countryCode
                     && city.Latitude >= box.MinLatitude && city.Latitude <= box.MaxLatitude
                     && city.Longitude >= box.MinLongitude && city.Longitude <= box.MaxLongitude
               select new CityCandidate(city.Id, city.Name, region.Name, city.Latitude, city.Longitude))
            .ToListAsync(cancellationToken);
}
