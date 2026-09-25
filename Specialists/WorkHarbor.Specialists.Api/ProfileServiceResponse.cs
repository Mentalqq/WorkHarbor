using WorkHarbor.Specialists.Application.Services;

namespace WorkHarbor.Specialists.Api;

public sealed record ProfileServiceResponse(Guid Id, Guid CatalogServiceId, Guid TradeId, decimal Price)
{
    public static ProfileServiceResponse From(ProfileServiceItem item) =>
        new(item.Id, item.CatalogServiceId, item.TradeId, item.Price);
}
