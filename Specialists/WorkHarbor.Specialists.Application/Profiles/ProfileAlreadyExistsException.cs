namespace WorkHarbor.Specialists.Application.Profiles;

public sealed class ProfileAlreadyExistsException(Exception? innerException = null)
    : Exception("A specialist profile already exists for this account.", innerException);
