using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class ExternalSignInService
{
    private readonly IExternalIdentityValidator _validator;
    private readonly SignInCompletionService _signIn;

    public ExternalSignInService(IExternalIdentityValidator validator, SignInCompletionService signIn)
    {
        _validator = validator;
        _signIn = signIn;
    }

    public async Task<AuthenticatedSession> SignInAsync(
        AuthProvider provider, string idToken, CancellationToken cancellationToken)
    {
        // Without this a Phone-provider lookup would sign in as a phone credential with no OTP.
        if (provider == AuthProvider.Phone)
            throw new DomainRuleViolationException("External sign-in requires an external provider.");

        var identity = await _validator.ValidateAsync(provider, idToken, cancellationToken);
        var candidate = AuthCredentialEntity.CreateFromExternal(provider, identity.Subject, identity.Email);
        var photo = new ExternalPhotoRefresh(identity.PictureUrl);

        try
        {
            return await _signIn.CompleteAsync(candidate, identity.FullName, photo, cancellationToken);
        }
        catch (DuplicateAuthCredentialException)
        {
            // Two first sign-ins raced; the loser adopts the winner's credential instead of failing a valid sign-in.
            return await _signIn.CompleteAsync(candidate, identity.FullName, photo, cancellationToken);
        }
    }
}
