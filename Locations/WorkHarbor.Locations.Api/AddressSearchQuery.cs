namespace WorkHarbor.Locations.Api;

public sealed record AddressSearchQuery(string Q, string? Language, string? CountryCode);
