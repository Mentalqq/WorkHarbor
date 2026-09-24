namespace WorkHarbor.Identity.Api.Users;

// Nullable coordinates: an omitted one must fail validation instead of silently binding to 0.
public sealed record UpdateLocationRequest(
    string CountryCode,
    string City,
    string? Region,
    string Address,
    double? Latitude,
    double? Longitude,
    string? PostalCode,
    bool IsAddressPrivate);
