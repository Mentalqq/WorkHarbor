namespace WorkHarbor.Specialists.Application.Services;

public sealed class ServiceAlreadyAddedException(Exception? innerException = null)
    : Exception("This service is already on the profile.", innerException);
