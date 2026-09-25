using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Repositories;

public sealed class RegionRepository : IRegionRepository
{
    private readonly LocationsModuleDbContext _db;

    public RegionRepository(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<RegionEntity>> SearchAsync(
        string countryCode, string query, int maxResults, CancellationToken cancellationToken)
    {
        var countryId = await _db.Countries.AsNoTracking()
            .Where(c => c.IsoCode == countryCode)
            .Select(c => (Guid?)c.Id)
            .SingleOrDefaultAsync(cancellationToken);

        if (countryId is null)
            return [];

        var pattern = LikePattern.Contains(query);

        return await _db.Regions.AsNoTracking()
            .Where(r => r.CountryId == countryId)
            .Where(r => EF.Functions.ILike(r.Name, pattern))
            .OrderBy(r => r.Name)
            .Take(maxResults)
            .ToListAsync(cancellationToken);
    }
}
