namespace WorkHarbor.Locations.Infrastructure.Import;

public static class GeoNamesAdmin1Parser
{
    // admin1CodesASCII.txt columns (tab-separated): "CC.admin1code", name, asciiname, geonameid.
    public static GeoNamesAdmin1Region? Parse(string line, IReadOnlySet<string> countryCodes)
    {
        var fields = line.Split('\t');
        if (fields.Length < 3)
            return null;

        var codeParts = fields[0].Split('.', 2);
        if (codeParts.Length != 2 || !countryCodes.Contains(codeParts[0]))
            return null;

        var asciiName = fields[2].Trim();
        return asciiName.Length == 0 ? null : new GeoNamesAdmin1Region(codeParts[0], codeParts[1], asciiName);
    }
}
