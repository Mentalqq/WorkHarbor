namespace WorkHarbor.Specialists.Api;

public sealed record AvailabilityWindowRequest(string? DayOfWeek, TimeOnly? Start, TimeOnly? End);
