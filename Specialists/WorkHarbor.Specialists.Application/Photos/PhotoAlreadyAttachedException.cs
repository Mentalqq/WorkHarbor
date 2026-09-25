namespace WorkHarbor.Specialists.Application.Photos;

public sealed class PhotoAlreadyAttachedException(Exception? innerException = null)
    : Exception("This photo is already on the profile.", innerException);
