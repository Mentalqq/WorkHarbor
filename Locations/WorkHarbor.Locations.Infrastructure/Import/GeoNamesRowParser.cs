using System.Globalization;
using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Infrastructure.Import;

public static class GeoNamesRowParser
{
    // PPLH/PPLQ/PPLW: historical, abandoned, or destroyed - no longer real places. PPLR: religious sites, not settlements.
    // PPLX: a section/neighborhood of another populated place, not a distinct city/village a user would pick.
    private static readonly HashSet<string> ExcludedFeatureCodes = ["PPLH", "PPLQ", "PPLW", "PPLR", "PPLX"];

    // GeoNames main dump columns (tab-separated): geonameid,name,asciiname,alternatenames,lat,lon,
    // feature class,feature code,country code,cc2,admin1,admin2,admin3,admin4,population,elevation,dem,timezone,moddate.
    public static GeoNamesRow? ParsePopulatedPlace(string line)
    {
        var fields = line.Split('\t');
        if (fields.Length < 18)
            return null;

        if (fields[6] != "P" || ExcludedFeatureCodes.Contains(fields[7]))
            return null;

        var asciiName = fields[2].Trim();
        var countryCode = fields[8].Trim();
        var admin1Code = fields[10].Trim();
        var timeZone = fields[17].Trim();

        if (asciiName.Length == 0 || countryCode.Length == 0 || admin1Code.Length == 0 || timeZone.Length == 0)
            return null;

        if (!double.TryParse(fields[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude)
            || !double.TryParse(fields[5], NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude)
            || !GeoCoordinates.IsValidLatitude(latitude)
            || !GeoCoordinates.IsValidLongitude(longitude))
            return null;

        // An empty population column means unknown, which the filter treats as zero.
        _ = long.TryParse(fields[14], NumberStyles.None, CultureInfo.InvariantCulture, out var population);

        return new GeoNamesRow(asciiName, countryCode, admin1Code, fields[7], timeZone, latitude, longitude, population);
    }
}
