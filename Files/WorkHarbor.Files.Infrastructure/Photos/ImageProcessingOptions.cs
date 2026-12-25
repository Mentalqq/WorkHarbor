using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Infrastructure.Photos;

public sealed class ImageProcessingOptions
{
    public const string SectionName = "Files";

    public int ThumbnailLongSide { get; set; } = 320;

    public int ThumbnailQuality { get; set; } = 70;

    public Dictionary<FilePurpose, PhotoEncodingOptions>? Photos { get; set; }
}
