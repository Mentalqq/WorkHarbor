namespace WorkHarbor.Specialists.Application.Search;

public sealed record SpecialistRowPage(IReadOnlyList<SpecialistCardRow> Rows, int Total);
