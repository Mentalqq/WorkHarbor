using FluentValidation;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Api;

public sealed class SetBioRequestValidator : AbstractValidator<SetBioRequest>
{
    public SetBioRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Bio).NotEmpty()
            .Must(bio => bio.Trim().Length is >= SpecialistProfileEntity.MinBioLength and <= SpecialistProfileEntity.MaxBioLength)
            .WithMessage($"Bio must be {SpecialistProfileEntity.MinBioLength}-{SpecialistProfileEntity.MaxBioLength} characters.");
    }
}
