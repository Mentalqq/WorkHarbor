using SkiaSharp;

namespace WorkHarbor.Files.Infrastructure.Tests;

internal static class TestImages
{
    private const int ExifMarkerLength = 34;

    public static byte[] Create(int width, int height, SKEncodedImageFormat format)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            using var gradient = new SKPaint
            {
                Shader = SKShader.CreateLinearGradient(
                    new SKPoint(0, 0), new SKPoint(width, height), [SKColors.OrangeRed, SKColors.SteelBlue], SKShaderTileMode.Clamp),
            };
            canvas.DrawRect(0, 0, width, height, gradient);

            var random = new Random(42);
            using var circle = new SKPaint { IsAntialias = true };
            for (var i = 0; i < 60; i++)
            {
                circle.Color = new SKColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256), 200);
                canvas.DrawCircle(random.Next(width), random.Next(height), random.Next(10, Math.Max(11, width / 12)), circle);
            }
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(format, 92);
        return encoded.ToArray();
    }

    // Splices an APP1/Exif segment holding only the orientation tag right after the JPEG start-of-image marker.
    public static byte[] WithExifOrientation(byte[] jpeg, byte orientation)
    {
        byte[] exif =
        [
            0xFF, 0xE1, 0x00, ExifMarkerLength,
            0x45, 0x78, 0x69, 0x66, 0x00, 0x00,
            0x4D, 0x4D, 0x00, 0x2A, 0x00, 0x00, 0x00, 0x08,
            0x00, 0x01,
            0x01, 0x12, 0x00, 0x03, 0x00, 0x00, 0x00, 0x01, 0x00, orientation, 0x00, 0x00,
            0x00, 0x00, 0x00, 0x00,
        ];

        return [.. jpeg[..2], .. exif, .. jpeg[2..]];
    }

    public static SKImageInfo ReadInfo(byte[] encoded)
    {
        using var codec = SKCodec.Create(new MemoryStream(encoded))
            ?? throw new InvalidOperationException("Not a decodable image.");

        return codec.Info;
    }
}
