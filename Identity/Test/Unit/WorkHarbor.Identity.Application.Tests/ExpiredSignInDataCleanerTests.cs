using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.SharedKernel.Time;
using static WorkHarbor.Identity.Application.Tests.TestData;

namespace WorkHarbor.Identity.Application.Tests;

public class ExpiredSignInDataCleanerTests
{
    [Fact]
    public async Task CleanAsync_DeletesCodesOlderThanTwoDaysAndSessionsExpiredByNow()
    {
        var codes = Substitute.For<IOtpCodeRepository>();
        var sessions = Substitute.For<IRefreshSessionRepository>();
        var clock = Substitute.For<IClock>();
        clock.UtcNow.Returns(Now);
        codes.DeleteIssuedBeforeAsync(Now.AddHours(-48), Arg.Any<CancellationToken>()).Returns(3);
        sessions.DeleteExpiredAsync(Now, Arg.Any<CancellationToken>()).Returns(2);

        var removed = await new ExpiredSignInDataCleaner(codes, sessions, clock).CleanAsync(CancellationToken.None);

        Assert.Equal(5, removed);
    }
}
