using FluentValidation;

namespace WorkHarbor.Specialists.Api;

public sealed class CreateProfileRequestValidator : AbstractValidator<CreateProfileRequest>
{
    public CreateProfileRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
    }
}
