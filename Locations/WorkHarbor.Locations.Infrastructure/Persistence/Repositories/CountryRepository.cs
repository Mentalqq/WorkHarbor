using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Application.Countries;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Repositories;

public sealed class CountryRepository : ICountryRepository
{
    private readonly LocationsModuleDbContext _db;

    public CountryRepository(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CountryEntity>> GetEnabledAsync(CancellationToken cancellationToken) =>
        await _db.Countries.AsNoTracking()
            .Where(c => c.IsEnabled)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
}
