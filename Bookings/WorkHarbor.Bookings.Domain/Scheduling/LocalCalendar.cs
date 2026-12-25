namespace WorkHarbor.Bookings.Domain.Scheduling;

public static class LocalCalendar
{
    public static DateOnly DateOf(DateTime utc, string timeZoneId) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById(timeZoneId)));
}
