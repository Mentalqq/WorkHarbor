namespace WorkHarbor.Bookings.Api;

public sealed record BookedServiceResponse(Guid CatalogServiceId, string Key, string Name);
