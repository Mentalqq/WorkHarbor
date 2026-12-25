using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Users;

namespace WorkHarbor.Identity.Application.Accounts;

public sealed class AccountService
{
    private readonly IUserRepository _users;
    private readonly IAuthCredentialRepository _credentials;
    private readonly LiveSessionGuard _liveSession;
    private readonly SessionIssuer _issuer;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly SessionOptions _options;

    public AccountService(
        IUserRepository users,
        IAuthCredentialRepository credentials,
        LiveSessionGuard liveSession,
        SessionIssuer issuer,
        IIdentityUnitOfWork unitOfWork,
        SessionOptions options)
    {
        _users = users;
        _credentials = credentials;
        _liveSession = liveSession;
        _issuer = issuer;
        _unitOfWork = unitOfWork;
        _options = options;
    }

    public async Task<IReadOnlyList<AccountSummary>> ListAsync(Guid authCredentialId, CancellationToken cancellationToken)
    {
        var accounts = await _users.ListByAuthCredentialAsync(authCredentialId, cancellationToken);

        return accounts.Select(AccountSummary.From).ToList();
    }

    public async Task<AuthenticatedSession> AddAsync(Guid currentUserId, Guid currentSessionId, CancellationToken cancellationToken)
    {
        await _liveSession.RequireAsync(currentSessionId, cancellationToken);

        var current = await _users.FindByIdAsync(currentUserId, cancellationToken) ?? throw new UserNotFoundException();
        var credential = await _credentials.FindByIdAsync(current.AuthCredentialId, cancellationToken) ?? throw new UserNotFoundException();

        if (await _users.CountByAuthCredentialAsync(credential.Id, cancellationToken) >= _options.MaxAccountsPerAuthCredential)
            throw new AccountLimitReachedException(_options.MaxAccountsPerAuthCredential);

        var added = current.CreateSiblingAccount();
        _users.Add(added);

        var tokens = _issuer.IssueInNewFamily(added);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthenticatedSession(tokens, UserProfile.From(added, credential));
    }
}
