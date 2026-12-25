namespace WorkHarbor.Bookings.Application.Bookings;

public sealed record BookingPage(IReadOnlyList<BookingView> Items, int Page, int PageSize, int Total);
