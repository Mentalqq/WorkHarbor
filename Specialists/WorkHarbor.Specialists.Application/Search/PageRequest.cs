namespace WorkHarbor.Specialists.Application.Search;

public sealed record PageRequest(int Page, int PageSize)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    // A huge page number must give an empty page, not an overflowed negative offset.
    public int Offset => (int)Math.Min((Page - 1L) * PageSize, int.MaxValue);

    public static PageRequest From(int? page, int? pageSize) => new(page ?? 1, pageSize ?? DefaultPageSize);
}
