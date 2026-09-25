namespace WorkHarbor.Specialists.Application.Catalog;

public sealed record TradeSeed(string Key, string Name, int SortOrder, IReadOnlyList<ServiceSeed> Services);
