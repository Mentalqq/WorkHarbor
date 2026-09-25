using SkiaSharp;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Infrastructure.Photos;

public sealed class SkiaImageProcessor : IImageProcessor
{
    private static readonly SKSamplingOptions DownscaleSampling = new(SKCubicResampler.Mitchell);

    // Orientation moves whole pixels, so no filtering.
    private static readonly SKSamplingOptions ExactSampling = new(SKFilterMode.Nearest);

    private readonly ImageProcessingOptions _options;
    private readonly FilesOptions _limits;

    public SkiaImageProcessor(ImageProcessingOptions options, FilesOptions limits)
    {
        _options = options;
        _limits = limits;
    }

    public ProcessedImage Process(byte[] source, FilePurpose purpose)
    {
        var photo = PhotoFor(purpose);

        using var data = SKData.CreateCopy(source);
        using var codec = SKCodec.Create(data) ?? throw new InvalidImageException();

        var header = codec.Info;
        if (header.Width <= 0 || header.Height <= 0)
            throw new InvalidImageException();
        if (Math.Max(header.Width, header.Height) > _limits.MaxSourceLongSide
            || (long)header.Width * header.Height > _limits.MaxSourcePixels)
            throw new ImageDimensionsTooLargeException(_limits.MaxSourceLongSide, _limits.MaxSourcePixels);

        var pixelInfo = new SKImageInfo(header.Width, header.Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var decoded = SKBitmap.Decode(codec, pixelInfo) ?? throw new InvalidImageException();

        using var oriented = codec.EncodedOrigin == SKEncodedOrigin.TopLeft ? null : Orient(decoded, codec.EncodedOrigin);
        var upright = oriented ?? decoded;

        using var main = FitLongSide(upright, photo.MaxLongSide);
        using var thumbnail = FitLongSide(main, _options.ThumbnailLongSide);

        return new ProcessedImage(EncodeWebp(main, photo.Quality), EncodeWebp(thumbnail, _options.ThumbnailQuality));
    }

    private PhotoEncodingOptions PhotoFor(FilePurpose purpose) =>
        _options.Photos is { } photos && photos.TryGetValue(purpose, out var photo)
            ? photo
            : throw new InvalidOperationException($"No image settings configured for purpose '{purpose}'.");

    // Never upscales: a source already within the limit is copied as is.
    private static SKBitmap FitLongSide(SKBitmap source, int maxLongSide)
    {
        var longSide = Math.Max(source.Width, source.Height);
        if (longSide <= maxLongSide)
            return source.Copy();

        var scale = (double)maxLongSide / longSide;
        var target = new SKImageInfo(
            Math.Max(1, (int)Math.Round(source.Width * scale)),
            Math.Max(1, (int)Math.Round(source.Height * scale)),
            source.ColorType,
            source.AlphaType);

        return source.Resize(target, DownscaleSampling) ?? throw new InvalidOperationException("Image resize failed.");
    }

    private static SKBitmap Orient(SKBitmap source, SKEncodedOrigin origin)
    {
        var swapsAxes = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
        var width = swapsAxes ? source.Height : source.Width;
        var height = swapsAxes ? source.Width : source.Height;

        var result = new SKBitmap(new SKImageInfo(width, height, source.ColorType, source.AlphaType));
        using var canvas = new SKCanvas(result);
        canvas.SetMatrix(OriginMatrix(origin, source.Width, source.Height));
        canvas.DrawBitmap(source, 0, 0, ExactSampling);

        return result;
    }

    // Maps a stored pixel to its upright position; w and h are the stored (pre-rotation) size.
    private static SKMatrix OriginMatrix(SKEncodedOrigin origin, int w, int h) => origin switch
    {
        SKEncodedOrigin.TopRight => Matrix(-1, 0, w, 0, 1, 0),
        SKEncodedOrigin.BottomRight => Matrix(-1, 0, w, 0, -1, h),
        SKEncodedOrigin.BottomLeft => Matrix(1, 0, 0, 0, -1, h),
        SKEncodedOrigin.LeftTop => Matrix(0, 1, 0, 1, 0, 0),
        SKEncodedOrigin.RightTop => Matrix(0, -1, h, 1, 0, 0),
        SKEncodedOrigin.RightBottom => Matrix(0, -1, h, -1, 0, w),
        SKEncodedOrigin.LeftBottom => Matrix(0, 1, 0, -1, 0, w),
        _ => SKMatrix.Identity,
    };

    private static SKMatrix Matrix(float scaleX, float skewX, float transX, float skewY, float scaleY, float transY) =>
        new(scaleX, skewX, transX, skewY, scaleY, transY, 0, 0, 1);

    private static byte[] EncodeWebp(SKBitmap bitmap, int quality)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Webp, quality)
            ?? throw new InvalidOperationException("WebP encoding failed.");

        return encoded.ToArray();
    }
}
