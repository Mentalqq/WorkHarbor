namespace WorkHarbor.Notifications.Api;

public sealed record CategoryPreferenceRequest(string? Category, bool? Push, bool? Sound);
