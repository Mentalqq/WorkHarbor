namespace WorkHarbor.Files.Application.Photos;

public sealed class FileTooLargeException(int maxBytes) : Exception($"The file must be at most {maxBytes} bytes.");
