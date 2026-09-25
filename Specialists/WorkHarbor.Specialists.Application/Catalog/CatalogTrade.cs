namespace WorkHarbor.Specialists.Application.Catalog;

public sealed record CatalogTrade(Guid Id, string Key, string Name, IReadOnlyList<CatalogServiceItem> Services);
