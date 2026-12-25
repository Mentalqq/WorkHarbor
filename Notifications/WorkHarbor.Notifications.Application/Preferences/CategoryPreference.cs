using WorkHarbor.Notifications.Domain.Enums;

namespace WorkHarbor.Notifications.Application.Preferences;

public sealed record CategoryPreference(NotificationCategory Category, bool Push, bool Sound);
