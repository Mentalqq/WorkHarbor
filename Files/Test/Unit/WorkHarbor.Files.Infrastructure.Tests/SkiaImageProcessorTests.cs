using System.Text;
using SkiaSharp;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Infrastructure.Photos;

namespace WorkHarbor.Files.Infrastructure.Tests;

public class SkiaImageProcessorTests
{
    private static ImageProcessingOptions DefaultOptions() => new()
    {
        ThumbnailLongSide = 320,
        ThumbnailQuality = 70,
        Photos = new Dictionary<FilePurpose, PhotoEncodingOptions>
        {
            [FilePurpose.ProfilePhoto] = new() { MaxLongSide = 512, Quality = 80 },
            [FilePurpose.WorkPhoto] = new() { MaxLongSide = 1280, Quality = 78 },
        },
    };

    private static SkiaImageProcessor CreateSut(int maxSourceLongSide = 12000) =>
        new(DefaultOptions(), new FilesOptions { MaxSourceLongSide = maxSourceLongSide });

    [Fact]
    public void Process_LargeSourceForWorkPhoto_ResizesToConfiguredLongSide()
    {
        var source = TestImages.Create(3000, 2000, SKEncodedImageFormat.Jpeg);

        var result = CreateSut().Process(source, FilePurpose.WorkPhoto);

        var info = TestImages.ReadInfo(result.Content);
        Assert.Equal(1280, info.Width);
        Assert.Equal(853, info.Height);
    }

    [Fact]
    public void Process_LargeSourceForProfilePhoto_ResizesToConfiguredLongSide()
    {
        var source = TestImages.Create(3000, 2000, SKEncodedImageFormat.Jpeg);

        var result = CreateSut().Process(source, FilePurpose.ProfilePhoto);

        var info = TestImages.ReadInfo(result.Content);
        Assert.Equal(512, info.Width);
        Assert.Equal(341, info.Height);
    }

    [Fact]
    public void Process_PortraitSource_CapsTheHeight()
    {
        var source = TestImages.Create(2000, 3000, SKEncodedImageFormat.Png);

        var result = CreateSut().Process(source, FilePurpose.WorkPhoto);

        var info = TestImages.ReadInfo(result.Content);
        Assert.Equal(853, info.Width);
        Assert.Equal(1280, info.Height);
    }

    [Fact]
    public void Process_SmallSource_IsNeverUpscaled()
    {
        var source = TestImages.Create(400, 300, SKEncodedImageFormat.Png);

        var result = CreateSut().Process(source, FilePurpose.WorkPhoto);

        var content = TestImages.ReadInfo(result.Content);
        var thumbnail = TestImages.ReadInfo(result.Thumbnail);
        Assert.Equal(400, content.Width);
        Assert.Equal(300, content.Height);
        Assert.Equal(320, thumbnail.Width);
        Assert.Equal(240, thumbnail.Height);
    }

    [Fact]
    public void Process_SourceSmallerThanThumbnail_ThumbnailIsNotUpscaled()
    {
        var source = TestImages.Create(200, 100, SKEncodedImageFormat.Png);

        var result = CreateSut().Process(source, FilePurpose.ProfilePhoto);

        var thumbnail = TestImages.ReadInfo(result.Thumbnail);
        Assert.Equal(200, thumbnail.Width);
        Assert.Equal(100, thumbnail.Height);
    }

    [Fact]
    public void Process_AnySource_ProducesWebpForContentAndThumbnail()
    {
        var source = TestImages.Create(800, 600, SKEncodedImageFormat.Jpeg);

        var result = CreateSut().Process(source, FilePurpose.WorkPhoto);

        AssertWebp(result.Content);
        AssertWebp(result.Thumbnail);
    }

    [Fact]
    public void Process_LargeSource_ThumbnailHasThreeHundredTwentyLongSide()
    {
        var source = TestImages.Create(3000, 2000, SKEncodedImageFormat.Jpeg);

        var result = CreateSut().Process(source, FilePurpose.WorkPhoto);

        var thumbnail = TestImages.ReadInfo(result.Thumbnail);
        Assert.Equal(320, thumbnail.Width);
        Assert.Equal(213, thumbnail.Height);
    }

    [Fact]
    public void Process_PhotoContent_IsSmallerThanLosslessPngOfTheSamePixels()
    {
        var png = TestImages.Create(1280, 853, SKEncodedImageFormat.Png);

        var result = CreateSut().Process(png, FilePurpose.WorkPhoto);

        Assert.True(result.Content.Length < png.Length, $"webp {result.Content.Length} bytes vs png {png.Length} bytes");
    }

    [Fact]
    public void Process_ExifOrientationSixtyDegrees_AppliesRotationBeforeResize()
    {
        var jpeg = TestImages.WithExifOrientation(TestImages.Create(600, 400, SKEncodedImageFormat.Jpeg), orientation: 6);

        var result = CreateSut().Process(jpeg, FilePurpose.WorkPhoto);

        var info = TestImages.ReadInfo(result.Content);
        Assert.Equal(400, info.Width);
        Assert.Equal(600, info.Height);
    }

    [Fact]
    public void Process_ExifSource_DropsMetadataFromOutput()
    {
        var jpeg = TestImages.WithExifOrientation(TestImages.Create(600, 400, SKEncodedImageFormat.Jpeg), orientation: 6);

        var result = CreateSut().Process(jpeg, FilePurpose.WorkPhoto);

        var text = Encoding.Latin1.GetString(result.Content);
        Assert.DoesNotContain("EXIF", text);
        Assert.DoesNotContain("XMP ", text);
    }

    [Fact]
    public void Process_SourceBeyondLongSideLimit_ThrowsBeforeDecoding()
    {
        var source = TestImages.Create(600, 300, SKEncodedImageFormat.Png);

        Assert.Throws<ImageDimensionsTooLargeException>(() => CreateSut(maxSourceLongSide: 500).Process(source, FilePurpose.WorkPhoto));
    }

    [Fact]
    public void Process_SourceOverPixelCapButUnderLongSideLimit_Throws()
    {
        var source = TestImages.Create(400, 300, SKEncodedImageFormat.Png);
        var sut = new SkiaImageProcessor(
            DefaultOptions(), new FilesOptions { MaxSourceLongSide = 12000, MaxSourcePixels = 119_999 });

        Assert.Throws<ImageDimensionsTooLargeException>(() => sut.Process(source, FilePurpose.WorkPhoto));
    }

    [Fact]
    public void Process_SourceExactlyAtLongSideLimit_IsAccepted()
    {
        var source = TestImages.Create(500, 300, SKEncodedImageFormat.Png);

        var result = CreateSut(maxSourceLongSide: 500).Process(source, FilePurpose.WorkPhoto);

        AssertWebp(result.Content);
    }

    [Fact]
    public void Process_CorruptBytesWithImageSignature_ThrowsInvalidImage()
    {
        byte[] corrupt = [0xFF, 0xD8, 0xFF, 0xE0, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08];

        Assert.Throws<InvalidImageException>(() => CreateSut().Process(corrupt, FilePurpose.WorkPhoto));
    }

    private static void AssertWebp(byte[] bytes)
    {
        Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
        Assert.Equal("WEBP", Encoding.ASCII.GetString(bytes, 8, 4));
    }
}
