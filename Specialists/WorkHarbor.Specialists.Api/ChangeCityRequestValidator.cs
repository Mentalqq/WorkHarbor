using FluentValidation;

namespace WorkHarbor.Specialists.Api;

public sealed class ChangeCityRequestValidator : AbstractValidator<ChangeCityRequest>
{
    public ChangeCityRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
    }
}
