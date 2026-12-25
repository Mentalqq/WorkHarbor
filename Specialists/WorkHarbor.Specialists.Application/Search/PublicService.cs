namespace WorkHarbor.Specialists.Application.Search;

public sealed record PublicService(Guid Id, Guid CatalogServiceId, Guid TradeId, string Key, string Name, decimal Price);
