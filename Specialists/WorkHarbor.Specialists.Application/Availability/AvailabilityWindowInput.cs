namespace WorkHarbor.Specialists.Application.Availability;

public sealed record AvailabilityWindowInput(DayOfWeek DayOfWeek, TimeOnly Start, TimeOnly End);
