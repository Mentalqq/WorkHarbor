namespace WorkHarbor.Locations.Infrastructure.Import;

public static class GeoNamesCityFilter
{
    // Capital and first-order seat of government: always kept, whatever their population.
    private static readonly HashSet<string> AlwaysKeptFeatureCodes = ["PPLC", "PPLA"];

    public static bool Keeps(GeoNamesRow row, long minPopulation) =>
        AlwaysKeptFeatureCodes.Contains(row.FeatureCode) || row.Population >= minPopulation;
}
