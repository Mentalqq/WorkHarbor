using FluentValidation;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Api.Auth;

public sealed class RequestOtpRequestValidator : AbstractValidator<RequestOtpRequest>
{
    public RequestOtpRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Phone).NotEmpty().Matches(PhoneNumberFormat.Pattern)
            .WithMessage("Phone must be in E.164 format, e.g. +380501234567.");
    }
}
