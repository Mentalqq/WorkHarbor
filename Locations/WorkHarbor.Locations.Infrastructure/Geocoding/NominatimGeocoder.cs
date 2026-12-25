using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Infrastructure.Geocoding;

public sealed class NominatimGeocoder : IGeocoder
{
    private readonly HttpClient _httpClient;
    private readonly GeocodingThrottle _throttle;

    public NominatimGeocoder(HttpClient httpClient, GeocodingThrottle throttle)
    {
        _httpClient = httpClient;
        _throttle = throttle;
    }

    public async Task<ReverseGeocodeResult?> ReverseAsync(
        double latitude, double longitude, string language, CancellationToken cancellationToken)
    {
        var uri = "reverse?format=jsonv2&addressdetails=1&zoom=18"
            + $"&lat={Format(latitude)}&lon={Format(longitude)}&accept-language={AcceptLanguage(language)}";

        var response = await GetAsync<NominatimReverseResponse>(uri, cancellationToken);

        if (response.Error is not null || response.Address is not { CountryCode: { Length: > 0 } countryCode } address)
            return null;

        return new ReverseGeocodeResult(
            countryCode.Trim().ToUpperInvariant(),
            address.Locality,
            NullIfBlank(address.State),
            NullIfBlank(address.Road),
            NullIfBlank(address.HouseNumber),
            NullIfBlank(address.PostalCode));
    }

    public async Task<IReadOnlyList<GeocodeMatch>> SearchAsync(
        string query, string language, string? countryCode, int maxResults, CancellationToken cancellationToken)
    {
        var uri = $"search?format=jsonv2&limit={maxResults}"
            + $"&q={Uri.EscapeDataString(query)}&accept-language={AcceptLanguage(language)}";
        if (countryCode is not null)
            uri += $"&countrycodes={Uri.EscapeDataString(countryCode.ToLowerInvariant())}";

        var items = await GetAsync<List<NominatimSearchItem>>(uri, cancellationToken);

        return items.Select(ToMatch).OfType<GeocodeMatch>().ToList();
    }

    private async Task<T> GetAsync<T>(string relativeUri, CancellationToken cancellationToken)
    {
        await _throttle.WaitTurnAsync(cancellationToken);

        try
        {
            using var response = await _httpClient.GetAsync(relativeUri, cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
                ?? throw new JsonException("The geocoder returned an empty body.");
        }
        // A cancelled token that is not ours is the HttpClient timeout.
        catch (Exception ex) when (
            ex is HttpRequestException or JsonException or NotSupportedException
            || (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new GeocoderUnavailableException(ex);
        }
    }

    private static GeocodeMatch? ToMatch(NominatimSearchItem item) =>
        !string.IsNullOrWhiteSpace(item.DisplayName)
        && double.TryParse(item.Latitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude)
        && double.TryParse(item.Longitude, NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude)
        && GeoCoordinates.IsValidLatitude(latitude)
        && GeoCoordinates.IsValidLongitude(longitude)
            ? new GeocodeMatch(item.DisplayName.Trim(), latitude, longitude)
            : null;

    private static string AcceptLanguage(string language) =>
        Uri.EscapeDataString(language == "en" ? "en" : $"{language},en");

    private static string Format(double value) => value.ToString("R", CultureInfo.InvariantCulture);

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
