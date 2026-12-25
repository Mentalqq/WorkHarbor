using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Search;

public sealed record LocationSummary(Guid Id, string Name)
{
    public static LocationSummary From(RegionEntity region) => new(region.Id, region.Name);

    public static LocationSummary From(CityEntity city) => new(city.Id, city.Name);
}
