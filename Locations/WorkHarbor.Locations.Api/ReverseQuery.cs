namespace WorkHarbor.Locations.Api;

// Nullable coordinates: an omitted one must fail validation instead of silently binding to 0.
public sealed record ReverseQuery(double? Latitude, double? Longitude, string? Language);
