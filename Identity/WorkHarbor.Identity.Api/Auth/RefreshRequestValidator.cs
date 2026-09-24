using FluentValidation;

namespace WorkHarbor.Identity.Api.Auth;

public sealed class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
    public RefreshRequestValidator()
    {
        // A real token is 43 chars (base64url of 32 bytes); the cap keeps oversized input from being hashed.
        RuleFor(x => x.RefreshToken).NotEmpty().MaximumLength(64);
    }
}
