using FluentValidation;

namespace WorkHarbor.Identity.Api.Users;

public sealed class SetPhotoRequestValidator : AbstractValidator<SetPhotoRequest>
{
    public SetPhotoRequestValidator()
    {
        RuleFor(x => x.FileId).NotEmpty();
    }
}
