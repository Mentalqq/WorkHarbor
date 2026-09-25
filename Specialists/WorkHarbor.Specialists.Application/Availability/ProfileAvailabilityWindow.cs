namespace WorkHarbor.Specialists.Application.Availability;

public sealed record ProfileAvailabilityWindow(DayOfWeek DayOfWeek, TimeOnly Start, TimeOnly End);
