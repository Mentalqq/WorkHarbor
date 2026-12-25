namespace WorkHarbor.Locations.Application.Search;

public sealed class CitySearchService
{
    public const int MaxResults = 50;

    private readonly ICityRepository _cities;

    public CitySearchService(ICityRepository cities)
    {
        _cities = cities;
    }

    public async Task<IReadOnlyList<LocationSummary>> SearchAsync(
        Guid regionId, string? query, CancellationToken cancellationToken)
    {
        var cities = await _cities.SearchAsync(regionId, query?.Trim() ?? "", MaxResults, cancellationToken);

        return cities.Select(LocationSummary.From).ToList();
    }
}
