using FluentValidation;

namespace WorkHarbor.Files.Api;

public sealed class UploadPhotoRequestValidator : AbstractValidator<UploadPhotoRequest>
{
    public UploadPhotoRequestValidator()
    {
        RuleFor(x => x.File).NotNull();
        RuleFor(x => x.Purpose)
            .Must(FilePurposeNames.IsKnown)
            .WithMessage($"Purpose must be '{FilePurposeNames.ProfilePhoto}' or '{FilePurposeNames.WorkPhoto}'.");
    }
}
