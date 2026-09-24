using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Repositories;

public sealed class CityRepository : ICityRepository
{
    private readonly LocationsModuleDbContext _db;

    public CityRepository(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CityEntity>> SearchAsync(
        Guid regionId, string query, int maxResults, CancellationToken cancellationToken) =>
        await _db.Cities.AsNoTracking()
            .Where(c => c.RegionId == regionId)
            .Where(c => query == "" || c.Name.Contains(query))
            .OrderBy(c => c.Name)
            .Take(maxResults)
            .ToListAsync(cancellationToken);
}
