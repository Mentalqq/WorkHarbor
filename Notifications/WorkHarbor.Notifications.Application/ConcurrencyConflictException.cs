namespace WorkHarbor.Notifications.Application;

public sealed class ConcurrencyConflictException(Exception innerException)
    : Exception("The resource was modified by another request. Retry.", innerException);
