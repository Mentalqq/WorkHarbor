using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Application.Auth;

public interface IExternalIdentityValidator
{
    // Throws InvalidExternalTokenException when the provider rejects the token.
    Task<ExternalIdentity> ValidateAsync(AuthProvider provider, string idToken, CancellationToken cancellationToken);
}
