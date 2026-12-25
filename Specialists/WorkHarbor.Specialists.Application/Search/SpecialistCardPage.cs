namespace WorkHarbor.Specialists.Application.Search;

public sealed record SpecialistCardPage(IReadOnlyList<SpecialistCard> Items, int Page, int PageSize, int Total);
