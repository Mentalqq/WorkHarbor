using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Search;

public interface ICityRepository
{
    // Empty when regionId matches no seeded region - typeahead, not an error condition.
    Task<IReadOnlyList<CityEntity>> SearchAsync(
        Guid regionId, string query, int maxResults, CancellationToken cancellationToken);
}
