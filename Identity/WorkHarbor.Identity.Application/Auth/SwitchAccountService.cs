using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.Identity.Application.Users;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class SwitchAccountService
{
    private readonly IUserRepository _users;
    private readonly IAuthCredentialRepository _credentials;
    private readonly LiveSessionGuard _liveSession;
    private readonly SessionRevoker _revoker;
    private readonly SessionIssuer _issuer;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public SwitchAccountService(
        IUserRepository users,
        IAuthCredentialRepository credentials,
        LiveSessionGuard liveSession,
        SessionRevoker revoker,
        SessionIssuer issuer,
        IIdentityUnitOfWork unitOfWork)
    {
        _users = users;
        _credentials = credentials;
        _liveSession = liveSession;
        _revoker = revoker;
        _issuer = issuer;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthenticatedSession> SwitchAsync(
        Guid currentSessionId, Guid authCredentialId, Guid targetUserId, CancellationToken cancellationToken)
    {
        var current = await _liveSession.RequireAsync(currentSessionId, cancellationToken);

        // Same answer for "no such account" and "another credential's account", so existence does not leak.
        var target = await _users.FindByIdAsync(targetUserId, cancellationToken);
        if (target is null || target.AuthCredentialId != authCredentialId)
            throw new AccountNotFoundException();

        var credential = await _credentials.FindByIdAsync(authCredentialId, cancellationToken) ?? throw new AccountNotFoundException();

        await _revoker.RevokeFamilyAsync(current.FamilyId, cancellationToken);

        var tokens = _issuer.IssueInNewFamily(target);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthenticatedSession(tokens, UserProfile.From(target, credential));
    }
}
