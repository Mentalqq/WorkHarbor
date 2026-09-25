using Microsoft.Extensions.Options;
using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Infrastructure.Photos;

public sealed class ImageProcessingOptionsValidator : IValidateOptions<ImageProcessingOptions>
{
    public ValidateOptionsResult Validate(string? name, ImageProcessingOptions options)
    {
        var failures = new List<string>();

        if (options.ThumbnailLongSide <= 0)
            failures.Add("Files:ThumbnailLongSide must be positive.");
        if (!IsQuality(options.ThumbnailQuality))
            failures.Add("Files:ThumbnailQuality must be between 1 and 100.");

        foreach (var purpose in Enum.GetValues<FilePurpose>())
        {
            if (options.Photos is null || !options.Photos.TryGetValue(purpose, out var photo))
            {
                failures.Add($"Files:Photos:{purpose} is required.");
                continue;
            }

            if (photo.MaxLongSide <= 0)
                failures.Add($"Files:Photos:{purpose}:MaxLongSide must be positive.");
            if (!IsQuality(photo.Quality))
                failures.Add($"Files:Photos:{purpose}:Quality must be between 1 and 100.");
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static bool IsQuality(int quality) => quality is >= 1 and <= 100;
}
