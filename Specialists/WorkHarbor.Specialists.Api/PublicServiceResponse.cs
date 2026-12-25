using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Api;

public sealed record PublicServiceResponse(Guid Id, Guid CatalogServiceId, Guid TradeId, string Key, string Name, decimal Price)
{
    public static PublicServiceResponse From(PublicService service) =>
        new(service.Id, service.CatalogServiceId, service.TradeId, service.Key, service.Name, service.Price);
}
