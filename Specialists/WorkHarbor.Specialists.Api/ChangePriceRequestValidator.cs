using FluentValidation;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Api;

public sealed class ChangePriceRequestValidator : AbstractValidator<ChangePriceRequest>
{
    public ChangePriceRequestValidator()
    {
        RuleFor(x => x.Price).GreaterThan(0).LessThanOrEqualTo(SpecialistServiceEntity.MaxPrice);
    }
}
