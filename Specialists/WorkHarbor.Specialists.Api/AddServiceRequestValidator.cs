using FluentValidation;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Api;

public sealed class AddServiceRequestValidator : AbstractValidator<AddServiceRequest>
{
    public AddServiceRequestValidator()
    {
        RuleFor(x => x.CatalogServiceId).NotEmpty();
        RuleFor(x => x.Price).GreaterThan(0).LessThanOrEqualTo(SpecialistServiceEntity.MaxPrice);
    }
}
