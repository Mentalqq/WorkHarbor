namespace WorkHarbor.Bookings.Domain.Scheduling;

// Half-open: End is not part of the range.
public sealed record TimeRange(DateTime Start, DateTime End);
