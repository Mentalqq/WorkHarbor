using WorkHarbor.Locations.Application.Search;

namespace WorkHarbor.Locations.Api;

public sealed record LocationResponse(Guid Id, string Name)
{
    public static LocationResponse From(LocationSummary summary) => new(summary.Id, summary.Name);
}
