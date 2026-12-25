using WorkHarbor.Bookings.Application.Bookings;

namespace WorkHarbor.Bookings.Api;

public sealed record BookingPageResponse(IReadOnlyList<BookingResponse> Items, int Page, int PageSize, int Total)
{
    public static BookingPageResponse From(BookingPage page) =>
        new(page.Items.Select(BookingResponse.From).ToList(), page.Page, page.PageSize, page.Total);
}
