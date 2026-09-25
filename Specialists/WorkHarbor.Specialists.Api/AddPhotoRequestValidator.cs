using FluentValidation;

namespace WorkHarbor.Specialists.Api;

public sealed class AddPhotoRequestValidator : AbstractValidator<AddPhotoRequest>
{
    public AddPhotoRequestValidator()
    {
        RuleFor(x => x.FileId).NotEmpty();
    }
}
