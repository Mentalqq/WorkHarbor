using WorkHarbor.Locations.Application.Countries;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Application.Resolve;

public sealed class ReverseGeocodeService
{
    private readonly IGeocoder _geocoder;
    private readonly ICountryRepository _countries;
    private readonly ICityCandidateRepository _candidates;
    private readonly CityResolveOptions _options;

    public ReverseGeocodeService(
        IGeocoder geocoder,
        ICountryRepository countries,
        ICityCandidateRepository candidates,
        CityResolveOptions options)
    {
        _geocoder = geocoder;
        _countries = countries;
        _candidates = candidates;
        _options = options;
    }

    public async Task<ResolvedAddress> ResolveAsync(
        double latitude, double longitude, string language, CancellationToken cancellationToken)
    {
        var place = await _geocoder.ReverseAsync(latitude, longitude, language, cancellationToken)
            ?? throw new AddressNotFoundException();

        var address = ComposeAddress(place.Road, place.HouseNumber);

        var enabledCountries = await _countries.GetEnabledAsync(cancellationToken);
        if (!enabledCountries.Any(country => country.IsoCode == place.CountryCode))
            return new ResolvedAddress(place.CountryCode, false, null, null, null, false, null, address, place.PostalCode);

        var candidates = await _candidates.FindInBoxAsync(
            place.CountryCode,
            GeoBoundingBox.Around(latitude, longitude, _options.MaxMatchDistanceKm),
            cancellationToken);

        return NearestCityFinder.FindNearest(candidates, latitude, longitude, _options.MaxMatchDistanceKm) is { } match
            ? new ResolvedAddress(
                place.CountryCode, true, match.City.CityId, match.City.CityName, match.City.RegionName,
                true, Math.Round(match.DistanceKm, 1), address, place.PostalCode)
            : new ResolvedAddress(
                place.CountryCode, true, null, place.Locality, place.State, false, null, address, place.PostalCode);
    }

    private static string? ComposeAddress(string? road, string? houseNumber)
    {
        if (string.IsNullOrWhiteSpace(road))
            return null;

        return string.IsNullOrWhiteSpace(houseNumber) ? road.Trim() : $"{road.Trim()}, {houseNumber.Trim()}";
    }
}
