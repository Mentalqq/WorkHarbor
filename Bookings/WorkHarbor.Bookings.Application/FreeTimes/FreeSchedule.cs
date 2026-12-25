namespace WorkHarbor.Bookings.Application.FreeTimes;

public sealed record FreeSchedule(string TimeZoneId, IReadOnlyList<FreeDay> Days);
