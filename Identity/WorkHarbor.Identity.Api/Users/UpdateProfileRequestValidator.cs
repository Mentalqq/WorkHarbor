using FluentValidation;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Api.Users;

public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.FullName).NotEmpty()
            .Must(value => value.Trim().Length <= UserEntity.MaxFullNameLength)
            .WithMessage($"Full name must be at most {UserEntity.MaxFullNameLength} characters.");
    }
}
