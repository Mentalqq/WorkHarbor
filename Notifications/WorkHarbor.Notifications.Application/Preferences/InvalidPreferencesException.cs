namespace WorkHarbor.Notifications.Application.Preferences;

public sealed class InvalidPreferencesException(string message) : Exception(message);
