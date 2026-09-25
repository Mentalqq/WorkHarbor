namespace WorkHarbor.Files.Application.Photos;

public sealed class PhotoInUseException() : Exception("This photo is attached and can only be changed by the feature that uses it.");
