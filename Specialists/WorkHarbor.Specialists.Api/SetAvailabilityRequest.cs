namespace WorkHarbor.Specialists.Api;

public sealed record SetAvailabilityRequest(IReadOnlyList<AvailabilityWindowRequest>? Windows);
