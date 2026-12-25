namespace WorkHarbor.Locations.Contracts;

public sealed record LocationLookupResult(
    Guid CityId,
    string CityName,
    Guid RegionId,
    string RegionName,
    Guid CountryId,
    string CountryName,
    string CountryIsoCode,
    string TimeZoneId,
    string CurrencyCode);
