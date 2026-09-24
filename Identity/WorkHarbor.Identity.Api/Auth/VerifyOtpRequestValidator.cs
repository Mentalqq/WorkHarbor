using FluentValidation;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Api.Auth;

public sealed class VerifyOtpRequestValidator : AbstractValidator<VerifyOtpRequest>
{
    public VerifyOtpRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Phone).NotEmpty().Matches(PhoneNumberFormat.Pattern)
            .WithMessage("Phone must be in E.164 format, e.g. +380501234567.");
        RuleFor(x => x.Code).NotEmpty().Matches(@"^[0-9]{6}\z")
            .WithMessage("Code must be exactly 6 digits.");
    }
}
