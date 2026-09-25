using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Infrastructure.Photos;

namespace WorkHarbor.Files.Infrastructure.Tests;

public class ImageProcessingOptionsValidatorTests
{
    private static ImageProcessingOptions Valid() => new()
    {
        Photos = new Dictionary<FilePurpose, PhotoEncodingOptions>
        {
            [FilePurpose.ProfilePhoto] = new() { MaxLongSide = 512, Quality = 80 },
            [FilePurpose.WorkPhoto] = new() { MaxLongSide = 1280, Quality = 78 },
        },
    };

    private readonly ImageProcessingOptionsValidator _sut = new();

    [Fact]
    public void Validate_CompleteConfiguration_Succeeds()
    {
        var result = _sut.Validate(null, Valid());

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_MissingPurpose_Fails()
    {
        var options = Valid();
        options.Photos?.Remove(FilePurpose.WorkPhoto);

        var result = _sut.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Contains("WorkPhoto", result.FailureMessage);
    }

    [Fact]
    public void Validate_NoPhotosSection_Fails()
    {
        var result = _sut.Validate(null, new ImageProcessingOptions());

        Assert.True(result.Failed);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Validate_QualityOutsideRange_Fails(int quality)
    {
        var options = Valid();
        options.Photos?[FilePurpose.ProfilePhoto].Quality = quality;

        var result = _sut.Validate(null, options);

        Assert.True(result.Failed);
    }

    [Fact]
    public void Validate_NonPositiveLongSide_Fails()
    {
        var options = Valid();
        options.Photos?[FilePurpose.ProfilePhoto].MaxLongSide = 0;

        var result = _sut.Validate(null, options);

        Assert.True(result.Failed);
    }
}
