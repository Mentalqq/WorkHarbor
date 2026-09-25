using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Application.Tests;

public class UnattachedPhotoDeleterTests
{
    private readonly IPublicPhotoRepository _photos = Substitute.For<IPublicPhotoRepository>();
    private readonly UnattachedPhotoDeleter _sut;
    private readonly Guid _owner = Guid.NewGuid();
    private readonly Guid _id = Guid.NewGuid();

    public UnattachedPhotoDeleterTests()
    {
        _sut = new UnattachedPhotoDeleter(_photos);
    }

    private void GivenPhoto(Guid owner, bool isAttached) =>
        _photos.FindStateAsync(_id, Arg.Any<CancellationToken>()).Returns(new PhotoState(owner, FilePurpose.WorkPhoto, isAttached));

    [Fact]
    public async Task DeleteAsync_OwnUnattachedPhoto_DeletesIt()
    {
        GivenPhoto(_owner, isAttached: false);
        _photos.HardDeleteUnattachedAsync(_id, Arg.Any<CancellationToken>()).Returns(1);

        await _sut.DeleteAsync(_id, _owner, CancellationToken.None);

        await _photos.Received(1).HardDeleteUnattachedAsync(_id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_AttachedPhoto_ThrowsInUseAndDeletesNothing()
    {
        GivenPhoto(_owner, isAttached: true);

        await Assert.ThrowsAsync<PhotoInUseException>(() => _sut.DeleteAsync(_id, _owner, CancellationToken.None));

        await _photos.DidNotReceive().HardDeleteUnattachedAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _photos.DidNotReceive().HardDeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_ForeignPhoto_ThrowsNotFound()
    {
        GivenPhoto(Guid.NewGuid(), isAttached: false);

        await Assert.ThrowsAsync<PhotoNotFoundException>(() => _sut.DeleteAsync(_id, _owner, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_MissingPhoto_IsNoOp()
    {
        await _sut.DeleteAsync(_id, _owner, CancellationToken.None);

        await _photos.DidNotReceive().HardDeleteUnattachedAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_AttachedBetweenCheckAndDelete_ThrowsInUse()
    {
        _photos.FindStateAsync(_id, Arg.Any<CancellationToken>()).Returns(
            new PhotoState(_owner, FilePurpose.WorkPhoto, false), new PhotoState(_owner, FilePurpose.WorkPhoto, true));
        _photos.HardDeleteUnattachedAsync(_id, Arg.Any<CancellationToken>()).Returns(0);

        await Assert.ThrowsAsync<PhotoInUseException>(() => _sut.DeleteAsync(_id, _owner, CancellationToken.None));
    }
}
