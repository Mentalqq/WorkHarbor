namespace WorkHarbor.SharedKernel.Exceptions;

public sealed class ConcurrencyConflictException(Exception innerException)
    : Exception("The resource was modified by another request. Retry.", innerException);
