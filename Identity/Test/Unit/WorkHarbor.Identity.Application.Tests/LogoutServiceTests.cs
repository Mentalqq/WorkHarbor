using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Exceptions;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class LogoutServiceTests
{
    private readonly IRefreshSessionRepository _sessions = Substitute.For<IRefreshSessionRepository>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly LogoutService _sut;
    private readonly UserEntity _user = AccountOf(PhoneCredential());

    public LogoutServiceTests()
    {
        _sut = new LogoutService(_sessions, new SessionRevoker(_sessions), _unitOfWork);
    }

    [Fact]
    public async Task LogoutAsync_ExistingSession_RevokesItsWholeFamilyAndNothingElse()
    {
        var session = SessionOf(_user, "token-1");
        var sameFamily = SessionOf(_user, "token-2", session.FamilyId);
        var otherFamily = SessionOf(_user, "token-3");
        _sessions.FindByIdAsync(session.Id, Arg.Any<CancellationToken>()).Returns(session);
        _sessions.FindLiveByFamilyAsync(session.FamilyId, Arg.Any<CancellationToken>()).Returns([session, sameFamily]);

        await _sut.LogoutAsync(session.Id, CancellationToken.None);

        _sessions.Received(1).Revoke(session);
        _sessions.Received(1).Revoke(sameFamily);
        _sessions.DidNotReceive().Revoke(otherFamily);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogoutAsync_SessionNamedByTheTokenWasRotated_StillRevokesTheLiveRestOfTheFamily()
    {
        var rotated = SessionOf(_user, "token-1");
        rotated.MarkRotated(Now);
        var successor = SessionOf(_user, "token-2", rotated.FamilyId);
        _sessions.FindByIdAsync(rotated.Id, Arg.Any<CancellationToken>()).Returns(rotated);
        _sessions.FindLiveByFamilyAsync(rotated.FamilyId, Arg.Any<CancellationToken>()).Returns([rotated, successor]);

        await _sut.LogoutAsync(rotated.Id, CancellationToken.None);

        _sessions.Received(1).Revoke(successor);
    }

    [Fact]
    public async Task LogoutAsync_SessionAlreadyRevoked_StillRevokesWhateverIsLiveInItsFamily()
    {
        var revoked = SessionOf(_user, "token-1");
        MarkRevoked(revoked);
        var straggler = SessionOf(_user, "token-2", revoked.FamilyId);
        _sessions.FindByIdAsync(revoked.Id, Arg.Any<CancellationToken>()).Returns(revoked);
        _sessions.FindLiveByFamilyAsync(revoked.FamilyId, Arg.Any<CancellationToken>()).Returns([straggler]);

        await _sut.LogoutAsync(revoked.Id, CancellationToken.None);

        _sessions.Received(1).Revoke(straggler);
    }

    [Fact]
    public async Task LogoutAsync_UnknownSession_SucceedsWithoutSaving()
    {
        _sessions.FindByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((RefreshSessionEntity?)null);

        await _sut.LogoutAsync(Guid.CreateVersion7(), CancellationToken.None);

        _sessions.DidNotReceive().Revoke(Arg.Any<RefreshSessionEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogoutAsync_ConcurrentRefreshConflictsOnce_ReloadsTheFamilyAndRevokesTheNewcomerToo()
    {
        var session = SessionOf(_user, "token-1");
        var newcomer = SessionOf(_user, "token-2", session.FamilyId);
        _sessions.FindByIdAsync(session.Id, Arg.Any<CancellationToken>()).Returns(session);
        _sessions.FindLiveByFamilyAsync(session.FamilyId, Arg.Any<CancellationToken>())
            .Returns([session], [session, newcomer]);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ConcurrencyConflictException(new Exception())), Task.CompletedTask);

        await _sut.LogoutAsync(session.Id, CancellationToken.None);

        _sessions.Received(1).Revoke(newcomer);
    }

    [Fact]
    public async Task LogoutAsync_ConflictPersists_StillCompletesWithoutThrowing()
    {
        var session = SessionOf(_user, "token-1");
        _sessions.FindByIdAsync(session.Id, Arg.Any<CancellationToken>()).Returns(session);
        _sessions.FindLiveByFamilyAsync(session.FamilyId, Arg.Any<CancellationToken>()).Returns([session]);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ConcurrencyConflictException(new Exception())));

        await _sut.LogoutAsync(session.Id, CancellationToken.None);

        await _unitOfWork.Received(2).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
