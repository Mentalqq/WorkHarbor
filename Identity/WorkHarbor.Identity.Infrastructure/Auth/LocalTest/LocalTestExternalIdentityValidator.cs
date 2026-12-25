using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Infrastructure.Auth.LocalTest;

// Development only. Token format: mock:<subject>:<email>:<fullName>; the name is last so it may contain a colon.
public sealed class LocalTestExternalIdentityValidator : IExternalIdentityValidator
{
    private const string Prefix = "mock";

    public Task<ExternalIdentity> ValidateAsync(AuthProvider provider, string idToken, CancellationToken cancellationToken)
    {
        var parts = idToken.Split(':', 4);
        if (parts.Length != 4 || parts[0] != Prefix || string.IsNullOrWhiteSpace(parts[1]))
            throw new InvalidExternalTokenException();

        return Task.FromResult(new ExternalIdentity(parts[1], NullIfBlank(parts[2]), NullIfBlank(parts[3]), PictureUrl: null));
    }

    private static string? NullIfBlank(string value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
