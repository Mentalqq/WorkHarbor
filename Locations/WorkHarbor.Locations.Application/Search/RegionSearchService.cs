namespace WorkHarbor.Locations.Application.Search;

public sealed class RegionSearchService
{
    public const int MaxResults = 50;

    private readonly IRegionRepository _regions;

    public RegionSearchService(IRegionRepository regions)
    {
        _regions = regions;
    }

    public async Task<IReadOnlyList<LocationSummary>> SearchAsync(
        string countryCode, string? query, CancellationToken cancellationToken)
    {
        var regions = await _regions.SearchAsync(
            countryCode.Trim().ToUpperInvariant(), query?.Trim() ?? "", MaxResults, cancellationToken);

        return regions.Select(LocationSummary.From).ToList();
    }
}
