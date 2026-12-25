using WorkHarbor.Bookings.Domain.Scheduling;

namespace WorkHarbor.Bookings.Application.FreeTimes;

public sealed record FreeDay(DateOnly Date, IReadOnlyList<TimeRange> Intervals);
