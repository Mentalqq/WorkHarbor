namespace WorkHarbor.Bookings.Api;

public sealed record ListBookingsRequest(string? As, string? Group, int? Page, int? PageSize)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    // Keeps the skip count inside int.
    public const int MaxPage = 1_000_000;
}
