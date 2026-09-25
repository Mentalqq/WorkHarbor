namespace WorkHarbor.Locations.Infrastructure.Import;

// dev-02 T4 launch scope (2026-09-24): Egypt and Ukraine only. Russia/USA import is deferred, not deleted code -
// add the two rows here and flip IsEnabled when their data is ready.
public static class GeoNamesCountries
{
    public static readonly IReadOnlyList<GeoNamesCountrySource> All =
    [
        new("EG", "Egypt", "EG.zip", "+20", "EGP", 26.8206, 30.8025, 5),
        new("UA", "Ukraine", "UA.zip", "+380", "UAH", 48.3794, 31.1656, 5),
    ];
}
