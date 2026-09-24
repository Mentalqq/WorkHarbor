using WorkHarbor.Locations.Application.Suggestions;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Infrastructure.Persistence.Repositories;

public sealed class CitySuggestionRepository : ICitySuggestionRepository
{
    private readonly LocationsModuleDbContext _db;

    public CitySuggestionRepository(LocationsModuleDbContext db)
    {
        _db = db;
    }

    public void Add(CitySuggestionEntity suggestion) => _db.CitySuggestions.Add(suggestion);
}
