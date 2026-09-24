using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Identity.Domain.ValueObjects;

public sealed class Location
{
    public const int MaxCityLength = 100;
    public const int MaxRegionLength = 200;
    public const int MaxAddressLength = 200;
    public const int MaxPostalCodeLength = 20;

    public string CountryCode { get; private set; }

    public string City { get; private set; }

    public string? Region { get; private set; }

    public string Address { get; private set; }

    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    public string? PostalCode { get; private set; }

    public bool IsAddressPrivate { get; private set; }

    private Location(
        string countryCode,
        string city,
        string? region,
        string address,
        double latitude,
        double longitude,
        string? postalCode,
        bool isAddressPrivate)
    {
        CountryCode = countryCode;
        City = city;
        Region = region;
        Address = address;
        Latitude = latitude;
        Longitude = longitude;
        PostalCode = postalCode;
        IsAddressPrivate = isAddressPrivate;
    }

    public static Location Create(
        string? countryCode,
        string? city,
        string? region,
        string? address,
        double latitude,
        double longitude,
        string? postalCode,
        bool isAddressPrivate)
    {
        var code = countryCode?.Trim().ToUpperInvariant();
        if (code is not { Length: 2 } || !code.All(char.IsAsciiLetterUpper))
            throw new DomainRuleViolationException("Country code must be two letters (ISO 3166-1 alpha-2).");

        var trimmedCity = city?.Trim();
        if (string.IsNullOrEmpty(trimmedCity))
            throw new DomainRuleViolationException("City is required.");

        var trimmedAddress = address?.Trim();
        if (string.IsNullOrEmpty(trimmedAddress))
            throw new DomainRuleViolationException("Address is required.");

        if (!GeoCoordinates.IsValidLatitude(latitude) || !GeoCoordinates.IsValidLongitude(longitude))
            throw new DomainRuleViolationException("Coordinates are out of range.");

        return new Location(
            code,
            Bounded(trimmedCity, MaxCityLength, "City"),
            BoundedOrNull(NullIfBlank(region), MaxRegionLength, "Region"),
            Bounded(trimmedAddress, MaxAddressLength, "Address"),
            latitude,
            longitude,
            BoundedOrNull(NullIfBlank(postalCode), MaxPostalCodeLength, "Postal code"),
            isAddressPrivate);
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string Bounded(string value, int maxLength, string field) =>
        value.Length > maxLength
            ? throw new DomainRuleViolationException($"{field} must be at most {maxLength} characters.")
            : value;

    private static string? BoundedOrNull(string? value, int maxLength, string field) =>
        value is null ? null : Bounded(value, maxLength, field);
}
