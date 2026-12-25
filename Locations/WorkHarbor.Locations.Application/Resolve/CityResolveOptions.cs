namespace WorkHarbor.Locations.Application.Resolve;

public sealed class CityResolveOptions
{
    public const string SectionName = "Locations:Resolve";

    public double MaxMatchDistanceKm { get; set; } = 25;
}
