using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Api;

public sealed record SpecialistPageResponse(IReadOnlyList<SpecialistCardResponse> Items, int Page, int PageSize, int Total)
{
    public static SpecialistPageResponse From(SpecialistCardPage page) =>
        new(page.Items.Select(SpecialistCardResponse.From).ToList(), page.Page, page.PageSize, page.Total);
}
