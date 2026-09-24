namespace WorkHarbor.Locations.Application.Geocoding;

// Both methods throw GeocoderUnavailableException when the provider cannot answer; ReverseAsync returns null when it has no address there.
public interface IGeocoder
{
    Task<ReverseGeocodeResult?> ReverseAsync(
        double latitude, double longitude, string language, CancellationToken cancellationToken);

    Task<IReadOnlyList<GeocodeMatch>> SearchAsync(
        string query, string language, string? countryCode, int maxResults, CancellationToken cancellationToken);
}
