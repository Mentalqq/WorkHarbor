using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Application.Photos;

// Throws InvalidImageException for undecodable input and ImageDimensionsTooLargeException past FilesOptions.MaxSourceLongSide.
public interface IImageProcessor
{
    ProcessedImage Process(byte[] source, FilePurpose purpose);
}
