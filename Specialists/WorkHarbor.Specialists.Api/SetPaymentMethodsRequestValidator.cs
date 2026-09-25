using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Api;

public sealed class SetPaymentMethodsRequestValidator : AbstractValidator<SetPaymentMethodsRequest>
{
    public SetPaymentMethodsRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Methods).NotNull()
            .Must(methods => methods is { Count: > 0 })
            .WithMessage("Pick at least one payment method.")
            .Must(methods => methods is not null && methods.All(method => EnumWireFormat.TryParse<PaymentMethod>(method, out _)))
            .WithMessage("Payment methods must be \"cash\", \"directtransfer\" or \"inapp\".")
            .Must(methods => methods is not null && methods.Select(method => method.ToLowerInvariant()).Distinct().Count() == methods.Count)
            .WithMessage("Payment methods must not repeat.");
    }
}
