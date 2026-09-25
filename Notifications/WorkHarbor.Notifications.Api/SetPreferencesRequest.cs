namespace WorkHarbor.Notifications.Api;

public sealed record SetPreferencesRequest(IReadOnlyList<CategoryPreferenceRequest>? Categories);
