using WorkHarbor.Locations.Domain.Exceptions;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Domain.Entities;

public sealed class CityEntity : BaseEntity
{
    public const int MaxNameLength = 200;
    public const int MaxTimeZoneLength = 64;

    public Guid RegionId { get; private set; }

    public string Name { get; private set; }

    public string TimeZone { get; private set; }

    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    private CityEntity(Guid regionId, string name, string timeZone, double latitude, double longitude)
    {
        RegionId = regionId;
        Name = name;
        TimeZone = timeZone;
        Latitude = latitude;
        Longitude = longitude;
    }

    public static CityEntity Create(Guid regionId, string? name, string? timeZone, double latitude, double longitude)
    {
        if (regionId == Guid.Empty)
            throw new DomainRuleViolationException("A city belongs to a region.");

        var trimmedName = name?.Trim();
        if (string.IsNullOrEmpty(trimmedName))
            throw new DomainRuleViolationException("City name is required.");
        if (trimmedName.Length > MaxNameLength)
            throw new DomainRuleViolationException($"City name must be at most {MaxNameLength} characters.");

        var trimmedZone = timeZone?.Trim();
        if (string.IsNullOrEmpty(trimmedZone))
            throw new DomainRuleViolationException("City time zone is required.");
        if (trimmedZone.Length > MaxTimeZoneLength)
            throw new DomainRuleViolationException($"City time zone must be at most {MaxTimeZoneLength} characters.");

        if (!GeoCoordinates.IsValidLatitude(latitude) || !GeoCoordinates.IsValidLongitude(longitude))
            throw new DomainRuleViolationException("City coordinates are out of range.");

        return new CityEntity(regionId, trimmedName, trimmedZone, latitude, longitude);
    }
}
