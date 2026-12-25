namespace WorkHarbor.Locations.Infrastructure.Import;

public sealed class GeoNamesImportOptions
{
    public const string SectionName = "Locations:Import";

    public long MinPopulation { get; set; } = 20000;
}
