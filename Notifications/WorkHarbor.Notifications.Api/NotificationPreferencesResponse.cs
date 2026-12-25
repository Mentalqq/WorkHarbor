using WorkHarbor.Notifications.Application.Preferences;

namespace WorkHarbor.Notifications.Api;

public sealed record NotificationPreferencesResponse(IReadOnlyList<CategoryPreferenceResponse> Categories)
{
    public static NotificationPreferencesResponse From(IReadOnlyList<CategoryPreference> preferences) =>
        new(preferences.Select(CategoryPreferenceResponse.From).ToList());
}
