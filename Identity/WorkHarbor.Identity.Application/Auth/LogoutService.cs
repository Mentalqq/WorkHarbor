using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class LogoutService
{
    private const int MaxAttempts = 2;

    private readonly IRefreshSessionRepository _sessions;
    private readonly SessionRevoker _revoker;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public LogoutService(IRefreshSessionRepository sessions, SessionRevoker revoker, IIdentityUnitOfWork unitOfWork)
    {
        _sessions = sessions;
        _revoker = revoker;
        _unitOfWork = unitOfWork;
    }

    // Idempotent and never fails on a concurrent refresh: a conflict reloads the family once, then logout is still a 204.
    public async Task LogoutAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var session = await _sessions.FindByIdAsync(sessionId, cancellationToken);
            if (session is null)
                return;

            await _revoker.RevokeFamilyAsync(session.FamilyId, cancellationToken);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return;
            }
            catch (ConcurrencyConflictException)
            {
            }
        }
    }
}
