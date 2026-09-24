namespace WorkHarbor.Locations.Api;

public sealed record CitySuggestionRequest(string CountryCode, string Name, double? Latitude, double? Longitude);
