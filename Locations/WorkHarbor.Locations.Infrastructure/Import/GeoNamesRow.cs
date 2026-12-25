namespace WorkHarbor.Locations.Infrastructure.Import;

public sealed record GeoNamesRow(
    string AsciiName,
    string CountryCode,
    string Admin1Code,
    string FeatureCode,
    string TimeZone,
    double Latitude,
    double Longitude,
    long Population);
