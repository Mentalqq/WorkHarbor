namespace WorkHarbor.Locations.Infrastructure.Import;

public sealed record GeoNamesCountrySource(
    string IsoCode, string Name, string DumpFileName, string DialCode, string CurrencyCode, double Latitude, double Longitude, double DefaultZoom);
