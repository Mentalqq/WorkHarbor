namespace WorkHarbor.Locations.Application.Geocoding;

public sealed class AddressSearchService
{
    public const int MaxResults = 5;

    private readonly IGeocoder _geocoder;

    public AddressSearchService(IGeocoder geocoder)
    {
        _geocoder = geocoder;
    }

    public async Task<IReadOnlyList<GeocodeMatch>> SearchAsync(
        string query, string language, string? countryCode, CancellationToken cancellationToken)
    {
        var country = string.IsNullOrWhiteSpace(countryCode) ? null : countryCode.Trim().ToUpperInvariant();

        var matches = await _geocoder.SearchAsync(query.Trim(), language, country, MaxResults, cancellationToken);

        return matches.Take(MaxResults).ToList();
    }
}
