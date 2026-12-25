using WorkHarbor.Files.Application.Photos;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Files.Application.Tests;

public class OrphanSweeperTests
{
    private static readonly DateTime Now = new(2026, 9, 25, 12, 0, 0, DateTimeKind.Utc);

    private readonly IPublicPhotoRepository _photos = Substitute.For<IPublicPhotoRepository>();
    private readonly IClock _clock = Substitute.For<IClock>();

    public OrphanSweeperTests()
    {
        _clock.UtcNow.Returns(Now);
    }

    [Fact]
    public async Task SweepAsync_DefaultConfig_DeletesUnattachedOlderThanTwentyFourHours()
    {
        var sut = new OrphanSweeper(_photos, _clock, new FilesOptions());

        await sut.SweepAsync(CancellationToken.None);

        await _photos.Received(1).HardDeleteUnattachedCreatedBeforeAsync(
            Now.AddHours(-24), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SweepAsync_ConfiguredMaxAge_UsesThatBoundary()
    {
        var sut = new OrphanSweeper(_photos, _clock, new FilesOptions { OrphanMaxAge = TimeSpan.FromHours(2) });

        await sut.SweepAsync(CancellationToken.None);

        await _photos.Received(1).HardDeleteUnattachedCreatedBeforeAsync(
            Now.AddHours(-2), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SweepAsync_ReturnsNumberOfRemovedPhotos()
    {
        _photos.HardDeleteUnattachedCreatedBeforeAsync(Arg.Any<DateTime>(), Arg.Any<CancellationToken>()).Returns(7);
        var sut = new OrphanSweeper(_photos, _clock, new FilesOptions());

        var removed = await sut.SweepAsync(CancellationToken.None);

        Assert.Equal(7, removed);
    }
}
