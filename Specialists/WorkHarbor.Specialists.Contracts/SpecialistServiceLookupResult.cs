namespace WorkHarbor.Specialists.Contracts;

public sealed record SpecialistServiceLookupResult(Guid ServiceId, Guid CatalogServiceId, string Key, string Name, decimal Price);
