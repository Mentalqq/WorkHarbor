using WorkHarbor.Locations.Application.Countries;

namespace WorkHarbor.Locations.Api;

public sealed record CountryResponse(
    Guid Id,
    string IsoCode,
    string Name,
    string DialCode,
    string CurrencyCode,
    double Latitude,
    double Longitude,
    double DefaultZoom)
{
    public static CountryResponse From(CountrySummary summary) =>
        new(
            summary.Id,
            summary.IsoCode,
            summary.Name,
            summary.DialCode,
            summary.CurrencyCode,
            summary.Latitude,
            summary.Longitude,
            summary.DefaultZoom);
}
