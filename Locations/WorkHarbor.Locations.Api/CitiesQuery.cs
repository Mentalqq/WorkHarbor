namespace WorkHarbor.Locations.Api;

public sealed record CitiesQuery(Guid RegionId, string? Q);
