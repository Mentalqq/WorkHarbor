using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Countries;

public sealed record CountrySummary(
    Guid Id,
    string IsoCode,
    string Name,
    string DialCode,
    string CurrencyCode,
    double Latitude,
    double Longitude,
    double DefaultZoom)
{
    public static CountrySummary From(CountryEntity country) =>
        new(
            country.Id,
            country.IsoCode,
            country.Name,
            country.DialCode,
            country.CurrencyCode,
            country.Latitude,
            country.Longitude,
            country.DefaultZoom);
}
