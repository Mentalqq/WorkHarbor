using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Domain.Entities;

namespace WorkHarbor.Files.Application.Tests;

public class FileStorageTests
{
    private static readonly byte[] JpegBytes = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46];
    private static readonly byte[] GifBytes = "GIF89a-not-supported"u8.ToArray();
    private static readonly ProcessedImage Processed = new([1, 2, 3], [4, 5]);

    private readonly IPublicPhotoRepository _photos = Substitute.For<IPublicPhotoRepository>();
    private readonly IFilesUnitOfWork _unitOfWork = Substitute.For<IFilesUnitOfWork>();
    private readonly IImageProcessor _processor = Substitute.For<IImageProcessor>();
    private readonly FilesOptions _options = new() { MaxUploadBytes = 64 };
    private readonly Guid _owner = Guid.NewGuid();

    private FileStorage CreateSut() => new(_photos, _unitOfWork, _processor, _options);

    [Fact]
    public async Task SaveAsync_NonImageBytes_ThrowsInvalidImageAndStoresNothing()
    {
        var sut = CreateSut();

        await Assert.ThrowsAsync<InvalidImageException>(() => sut.SaveAsync(
            FilePurpose.WorkPhoto, _owner, new MemoryStream("just some text"u8.ToArray()), CancellationToken.None));

        _processor.DidNotReceive().Process(Arg.Any<byte[]>(), Arg.Any<FilePurpose>());
        _photos.DidNotReceive().Add(Arg.Any<PublicPhotoEntity>());
    }

    [Fact]
    public async Task SaveAsync_EmptyStream_ThrowsInvalidImage()
    {
        var sut = CreateSut();

        await Assert.ThrowsAsync<InvalidImageException>(() => sut.SaveAsync(
            FilePurpose.WorkPhoto, _owner, new MemoryStream(), CancellationToken.None));
    }

    [Fact]
    public async Task SaveAsync_GifSignature_IsRejected()
    {
        var sut = CreateSut();

        await Assert.ThrowsAsync<InvalidImageException>(() => sut.SaveAsync(
            FilePurpose.WorkPhoto, _owner, new MemoryStream(GifBytes), CancellationToken.None));
    }

    [Fact]
    public async Task SaveAsync_JpegSignature_IsAcceptedWithoutAnyClientMetadata()
    {
        _processor.Process(Arg.Any<byte[]>(), FilePurpose.WorkPhoto).Returns(Processed);
        var sut = CreateSut();

        var stored = await sut.SaveAsync(FilePurpose.WorkPhoto, _owner, new MemoryStream(JpegBytes), CancellationToken.None);

        Assert.NotEqual(Guid.Empty, stored.FileId);
    }

    [Fact]
    public async Task SaveAsync_OverSizeCap_ThrowsFileTooLargeBeforeProcessing()
    {
        var oversize = new byte[_options.MaxUploadBytes + 1];
        JpegBytes.CopyTo(oversize, 0);
        var sut = CreateSut();

        await Assert.ThrowsAsync<FileTooLargeException>(() => sut.SaveAsync(
            FilePurpose.WorkPhoto, _owner, new MemoryStream(oversize), CancellationToken.None));

        _processor.DidNotReceive().Process(Arg.Any<byte[]>(), Arg.Any<FilePurpose>());
    }

    [Fact]
    public async Task SaveAsync_ExactlyAtSizeCap_IsAccepted()
    {
        var atCap = new byte[_options.MaxUploadBytes];
        JpegBytes.CopyTo(atCap, 0);
        _processor.Process(Arg.Any<byte[]>(), FilePurpose.ProfilePhoto).Returns(Processed);
        var sut = CreateSut();

        var stored = await sut.SaveAsync(FilePurpose.ProfilePhoto, _owner, new MemoryStream(atCap), CancellationToken.None);

        Assert.NotEqual(Guid.Empty, stored.FileId);
    }

    [Fact]
    public async Task SaveAsync_ValidImage_PersistsProcessedBytesAsUnattachedAndSavesOnce()
    {
        PublicPhotoEntity? added = null;
        _photos.When(p => p.Add(Arg.Any<PublicPhotoEntity>())).Do(call => added = call.Arg<PublicPhotoEntity>());
        _processor.Process(Arg.Any<byte[]>(), FilePurpose.ProfilePhoto).Returns(Processed);
        var sut = CreateSut();

        var stored = await sut.SaveAsync(FilePurpose.ProfilePhoto, _owner, new MemoryStream(JpegBytes), CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(added.Id, stored.FileId);
        Assert.Equal(_owner, added.OwnerUserId);
        Assert.Equal(FilePurpose.ProfilePhoto, added.Purpose);
        Assert.Equal(Processed.Content, added.Content);
        Assert.Equal(Processed.Thumbnail, added.Thumbnail);
        Assert.False(added.IsAttached);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task OpenAsync_ThumbnailVariant_ReturnsThumbnailBytesWithVariantETag()
    {
        var id = Guid.NewGuid();
        _photos.FindBlobAsync(id, FileVariant.Full, Arg.Any<CancellationToken>()).Returns(new PhotoBlob([1, 1], "image/webp"));
        _photos.FindBlobAsync(id, FileVariant.Thumbnail, Arg.Any<CancellationToken>()).Returns(new PhotoBlob([2], "image/webp"));
        var sut = CreateSut();

        var full = await sut.OpenAsync(id, FileVariant.Full, CancellationToken.None);
        var thumbnail = await sut.OpenAsync(id, FileVariant.Thumbnail, CancellationToken.None);

        Assert.NotNull(full);
        Assert.NotNull(thumbnail);
        Assert.Equal([1, 1], full.Bytes);
        Assert.Equal([2], thumbnail.Bytes);
        Assert.Equal("image/webp", thumbnail.ContentType);
        Assert.NotEqual(full.ETag, thumbnail.ETag);
    }

    [Fact]
    public async Task OpenAsync_MissingFile_ReturnsNull()
    {
        var sut = CreateSut();

        var result = await sut.OpenAsync(Guid.NewGuid(), FileVariant.Full, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task MarkAttachedAsync_MatchingUnattachedFile_SucceedsWithoutFurtherQueries()
    {
        var id = Guid.NewGuid();
        _photos.TryMarkAttachedAsync(id, _owner, FilePurpose.WorkPhoto, Arg.Any<CancellationToken>()).Returns(true);
        var sut = CreateSut();

        await sut.MarkAttachedAsync(FilePurpose.WorkPhoto, id, _owner, CancellationToken.None);

        await _photos.DidNotReceive().FindStateAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MarkAttachedAsync_NonOwner_ThrowsNotFound()
    {
        var id = Guid.NewGuid();
        _photos.FindStateAsync(id, Arg.Any<CancellationToken>()).Returns(new PhotoState(_owner, FilePurpose.WorkPhoto, false));
        var sut = CreateSut();

        await Assert.ThrowsAsync<PhotoNotFoundException>(
            () => sut.MarkAttachedAsync(FilePurpose.WorkPhoto, id, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task MarkAttachedAsync_MissingFile_ThrowsNotFound()
    {
        var sut = CreateSut();

        await Assert.ThrowsAsync<PhotoNotFoundException>(
            () => sut.MarkAttachedAsync(FilePurpose.WorkPhoto, Guid.NewGuid(), _owner, CancellationToken.None));
    }

    [Fact]
    public async Task MarkAttachedAsync_PurposeMismatch_ThrowsNotFound()
    {
        var id = Guid.NewGuid();
        _photos.FindStateAsync(id, Arg.Any<CancellationToken>()).Returns(new PhotoState(_owner, FilePurpose.ProfilePhoto, false));
        var sut = CreateSut();

        await Assert.ThrowsAsync<PhotoNotFoundException>(
            () => sut.MarkAttachedAsync(FilePurpose.WorkPhoto, id, _owner, CancellationToken.None));
    }

    [Fact]
    public async Task MarkAttachedAsync_AlreadyAttached_ThrowsInUse()
    {
        var id = Guid.NewGuid();
        _photos.FindStateAsync(id, Arg.Any<CancellationToken>()).Returns(new PhotoState(_owner, FilePurpose.WorkPhoto, true));
        var sut = CreateSut();

        await Assert.ThrowsAsync<PhotoInUseException>(
            () => sut.MarkAttachedAsync(FilePurpose.WorkPhoto, id, _owner, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_Owner_HardDeletesTheRow()
    {
        var id = Guid.NewGuid();
        _photos.FindStateAsync(id, Arg.Any<CancellationToken>()).Returns(new PhotoState(_owner, FilePurpose.WorkPhoto, true));
        var sut = CreateSut();

        await sut.DeleteAsync(id, _owner, CancellationToken.None);

        await _photos.Received(1).HardDeleteAsync(id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_NonOwner_ThrowsNotFoundAndDeletesNothing()
    {
        var id = Guid.NewGuid();
        _photos.FindStateAsync(id, Arg.Any<CancellationToken>()).Returns(new PhotoState(_owner, FilePurpose.WorkPhoto, false));
        var sut = CreateSut();

        await Assert.ThrowsAsync<PhotoNotFoundException>(
            () => sut.DeleteAsync(id, Guid.NewGuid(), CancellationToken.None));

        await _photos.DidNotReceive().HardDeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_MissingFile_IsNoOp()
    {
        var sut = CreateSut();

        await sut.DeleteAsync(Guid.NewGuid(), _owner, CancellationToken.None);

        await _photos.DidNotReceive().HardDeleteAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }
}
