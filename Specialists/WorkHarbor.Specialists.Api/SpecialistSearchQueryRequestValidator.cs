using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Api;

public sealed class SpecialistSearchQueryRequestValidator : AbstractValidator<SpecialistSearchQueryRequest>
{
    public SpecialistSearchQueryRequestValidator()
    {
        RuleFor(x => x.CityId).NotEmpty();
        RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MinPrice)
            .Must((query, minPrice) => !(minPrice > query.MaxPrice))
            .WithMessage("minPrice must not be greater than maxPrice.");
        RuleFor(x => x.PaymentMethod)
            .Must(value => EnumWireFormat.TryParse<PaymentMethod>(value, out _))
            .When(x => x.PaymentMethod is not null)
            .WithMessage("Payment method must be \"cash\", \"directtransfer\" or \"inapp\".");
        RuleFor(x => x.Sort)
            .Must(value => EnumWireFormat.TryParse<SpecialistSort>(value, out _))
            .When(x => x.Sort is not null)
            .WithMessage("Sort must be \"recommended\", \"pricelow\" or \"pricehigh\".");
        this.ValidPaging(x => x.Page, x => x.PageSize);
    }
}
