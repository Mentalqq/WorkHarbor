using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Search;

public interface IRegionRepository
{
    // Empty when countryCode matches no seeded country - typeahead, not an error condition.
    Task<IReadOnlyList<RegionEntity>> SearchAsync(
        string countryCode, string query, int maxResults, CancellationToken cancellationToken);
}
