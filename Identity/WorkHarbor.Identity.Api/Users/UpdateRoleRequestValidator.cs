using FluentValidation;

namespace WorkHarbor.Identity.Api.Users;

public sealed class UpdateRoleRequestValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Role).NotEmpty()
            .Must(value => WireFormat.TryParseRole(value, out _))
            .WithMessage("Role must be \"client\" or \"specialist\".");
    }
}
