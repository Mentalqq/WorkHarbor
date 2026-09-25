namespace WorkHarbor.Files.Application.Photos;

public sealed class ImageDimensionsTooLargeException(int maxLongSide, long maxPixels)
    : Exception($"The image must be at most {maxLongSide} pixels on its long side and {maxPixels} pixels in total.");
