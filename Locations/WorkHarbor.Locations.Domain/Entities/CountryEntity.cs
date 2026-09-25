using WorkHarbor.Locations.Domain.Exceptions;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Domain.Entities;

public sealed class CountryEntity : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxDialCodeLength = 8;
    public const double MaxZoom = 22;

    public string IsoCode { get; private set; }

    public string Name { get; private set; }

    public string DialCode { get; private set; }

    public string CurrencyCode { get; private set; }

    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    public double DefaultZoom { get; private set; }

    public bool IsEnabled { get; private set; }

    private CountryEntity(
        string isoCode,
        string name,
        string dialCode,
        string currencyCode,
        double latitude,
        double longitude,
        double defaultZoom,
        bool isEnabled)
    {
        IsoCode = isoCode;
        Name = name;
        DialCode = dialCode;
        CurrencyCode = currencyCode;
        Latitude = latitude;
        Longitude = longitude;
        DefaultZoom = defaultZoom;
        IsEnabled = isEnabled;
    }

    public static CountryEntity Create(
        string? isoCode,
        string? name,
        string? dialCode,
        string? currencyCode,
        double latitude,
        double longitude,
        double defaultZoom,
        bool isEnabled)
    {
        var code = isoCode?.Trim().ToUpperInvariant();
        if (code is not { Length: 2 } || !code.All(char.IsAsciiLetterUpper))
            throw new DomainRuleViolationException("Country ISO code must be two letters (ISO 3166-1 alpha-2).");

        var trimmedName = name?.Trim();
        if (string.IsNullOrEmpty(trimmedName))
            throw new DomainRuleViolationException("Country name is required.");
        if (trimmedName.Length > MaxNameLength)
            throw new DomainRuleViolationException($"Country name must be at most {MaxNameLength} characters.");

        var trimmedDialCode = dialCode?.Trim();
        if (trimmedDialCode is not { Length: > 1 } || trimmedDialCode[0] != '+' || !trimmedDialCode[1..].All(char.IsAsciiDigit))
            throw new DomainRuleViolationException("Country dial code must start with '+' followed by digits (e.g. +20).");
        if (trimmedDialCode.Length > MaxDialCodeLength)
            throw new DomainRuleViolationException($"Country dial code must be at most {MaxDialCodeLength} characters.");

        var currency = currencyCode?.Trim().ToUpperInvariant();
        if (currency is not { Length: 3 } || !currency.All(char.IsAsciiLetterUpper))
            throw new DomainRuleViolationException("Country currency code must be three letters (ISO 4217).");

        if (!GeoCoordinates.IsValidLatitude(latitude) || !GeoCoordinates.IsValidLongitude(longitude))
            throw new DomainRuleViolationException("Country centre coordinates are out of range.");
        if (!double.IsFinite(defaultZoom) || defaultZoom < 0 || defaultZoom > MaxZoom)
            throw new DomainRuleViolationException($"Country default zoom must be between 0 and {MaxZoom}.");

        return new CountryEntity(code, trimmedName, trimmedDialCode, currency, latitude, longitude, defaultZoom, isEnabled);
    }
}
