using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class SignInCompletionService
{
    private readonly IAuthCredentialRepository _credentials;
    private readonly IUserRepository _users;
    private readonly SessionIssuer _sessions;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public SignInCompletionService(
        IAuthCredentialRepository credentials, IUserRepository users, SessionIssuer sessions, IIdentityUnitOfWork unitOfWork)
    {
        _credentials = credentials;
        _users = users;
        _sessions = sessions;
        _unitOfWork = unitOfWork;
    }

    // The single SaveChanges of a sign-in: it also commits whatever the caller staged (e.g. the consumed OTP code).
    public async Task<AuthenticatedSession> CompleteAsync(
        AuthCredentialEntity candidate, string? fullName, ExternalPhotoRefresh? photo, CancellationToken cancellationToken)
    {
        var existing = await _credentials.FindByIdentityAsync(candidate.Provider, candidate.ExternalSubject, cancellationToken);
        var credential = existing ?? candidate;
        if (existing is null)
            _credentials.Add(candidate);

        var account = existing is null ? null : await FindOldestAccountAsync(credential.Id, photo is not null, cancellationToken);
        if (account is null)
        {
            account = UserEntity.Create(credential.Id, fullName);
            _users.Add(account);
        }

        if (photo is not null)
            account.SetExternalPhotoUrl(photo.Url);

        var tokens = _sessions.IssueInNewFamily(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthenticatedSession(tokens, UserProfile.From(account, credential));
    }

    private Task<UserEntity?> FindOldestAccountAsync(Guid authCredentialId, bool forUpdate, CancellationToken cancellationToken) =>
        forUpdate
            ? _users.FindOldestByAuthCredentialForUpdateAsync(authCredentialId, cancellationToken)
            : _users.FindOldestByAuthCredentialAsync(authCredentialId, cancellationToken);
}
