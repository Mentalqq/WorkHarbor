using WorkHarbor.Locations.Domain.Exceptions;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Domain.Entities;

public sealed class CitySuggestionEntity : BaseEntity
{
    public const int MaxNameLength = 200;

    public string CountryCode { get; private set; }

    public string Name { get; private set; }

    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    public Guid RequestedByUserId { get; private set; }

    private CitySuggestionEntity(string countryCode, string name, double latitude, double longitude, Guid requestedByUserId)
    {
        CountryCode = countryCode;
        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        RequestedByUserId = requestedByUserId;
    }

    public static CitySuggestionEntity Create(
        string? countryCode, string? name, double latitude, double longitude, Guid requestedByUserId)
    {
        var code = countryCode?.Trim().ToUpperInvariant();
        if (code is not { Length: 2 } || !code.All(char.IsAsciiLetterUpper))
            throw new DomainRuleViolationException("Country code must be two letters (ISO 3166-1 alpha-2).");

        var trimmedName = name?.Trim();
        if (string.IsNullOrEmpty(trimmedName))
            throw new DomainRuleViolationException("City name is required.");
        if (trimmedName.Length > MaxNameLength)
            throw new DomainRuleViolationException($"City name must be at most {MaxNameLength} characters.");

        if (!GeoCoordinates.IsValidLatitude(latitude) || !GeoCoordinates.IsValidLongitude(longitude))
            throw new DomainRuleViolationException("Coordinates are out of range.");

        if (requestedByUserId == Guid.Empty)
            throw new DomainRuleViolationException("A city suggestion is made by a user.");

        return new CitySuggestionEntity(code, trimmedName, latitude, longitude, requestedByUserId);
    }
}
