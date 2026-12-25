namespace WorkHarbor.Identity.Application.Auth;

// Stages the revocation; the calling use case owns the single SaveChanges.
public sealed class SessionRevoker
{
    private readonly IRefreshSessionRepository _sessions;

    public SessionRevoker(IRefreshSessionRepository sessions)
    {
        _sessions = sessions;
    }

    public async Task RevokeFamilyAsync(Guid familyId, CancellationToken cancellationToken)
    {
        foreach (var member in await _sessions.FindLiveByFamilyAsync(familyId, cancellationToken))
            _sessions.Revoke(member);
    }
}
