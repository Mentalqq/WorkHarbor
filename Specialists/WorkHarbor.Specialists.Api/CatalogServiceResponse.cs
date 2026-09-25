using WorkHarbor.Specialists.Application.Catalog;

namespace WorkHarbor.Specialists.Api;

public sealed record CatalogServiceResponse(Guid Id, string Key, string Name)
{
    public static CatalogServiceResponse From(CatalogServiceItem item) => new(item.Id, item.Key, item.Name);
}
