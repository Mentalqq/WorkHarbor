namespace WorkHarbor.Locations.Infrastructure.Import;

public sealed record GeoNamesCountrySource(
    string IsoCode, string Name, string DumpFileName, string DialCode, double Latitude, double Longitude, double DefaultZoom);
