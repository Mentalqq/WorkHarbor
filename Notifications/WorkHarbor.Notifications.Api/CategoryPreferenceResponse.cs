using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Notifications.Api;

public sealed record CategoryPreferenceResponse(string Category, bool Push, bool Sound)
{
    public static CategoryPreferenceResponse From(CategoryPreference preference) =>
        new(EnumWireFormat.ToWire(preference.Category), preference.Push, preference.Sound);
}
