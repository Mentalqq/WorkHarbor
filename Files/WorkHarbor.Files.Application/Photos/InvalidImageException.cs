namespace WorkHarbor.Files.Application.Photos;

public sealed class InvalidImageException() : Exception("The file must be a valid jpeg, png or webp image.");
