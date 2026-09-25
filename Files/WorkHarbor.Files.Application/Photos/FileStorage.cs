using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Domain.Entities;

namespace WorkHarbor.Files.Application.Photos;

public sealed class FileStorage : IFileStorage
{
    private const int CopyBufferSize = 81920;

    private readonly IPublicPhotoRepository _photos;
    private readonly IFilesUnitOfWork _unitOfWork;
    private readonly IImageProcessor _processor;
    private readonly FilesOptions _options;

    public FileStorage(
        IPublicPhotoRepository photos, IFilesUnitOfWork unitOfWork, IImageProcessor processor, FilesOptions options)
    {
        _photos = photos;
        _unitOfWork = unitOfWork;
        _processor = processor;
        _options = options;
    }

    public async Task<StoredFileInfo> SaveAsync(
        FilePurpose purpose, Guid ownerUserId, Stream content, CancellationToken cancellationToken)
    {
        var source = await ReadCappedAsync(content, cancellationToken);
        if (!ImageSignature.IsSupported(source))
            throw new InvalidImageException();

        var processed = _processor.Process(source, purpose);

        var photo = PublicPhotoEntity.Create(ownerUserId, purpose, processed.Content, processed.Thumbnail);
        _photos.Add(photo);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new StoredFileInfo(photo.Id);
    }

    public async Task<FileContent?> OpenAsync(Guid fileId, FileVariant variant, CancellationToken cancellationToken)
    {
        var blob = await _photos.FindBlobAsync(fileId, variant, cancellationToken);

        return blob is null ? null : new FileContent(blob.Bytes, blob.ContentType, FileETag.For(fileId, variant));
    }

    public async Task MarkAttachedAsync(
        FilePurpose purpose, Guid fileId, Guid ownerUserId, CancellationToken cancellationToken)
    {
        if (await _photos.TryMarkAttachedAsync(fileId, ownerUserId, purpose, cancellationToken))
            return;

        var state = await _photos.FindStateAsync(fileId, cancellationToken);
        if (state is null || state.OwnerUserId != ownerUserId || state.Purpose != purpose)
            throw new PhotoNotFoundException();

        throw new PhotoInUseException();
    }

    public async Task DeleteAsync(Guid fileId, Guid ownerUserId, CancellationToken cancellationToken)
    {
        var state = await _photos.FindStateAsync(fileId, cancellationToken);
        if (state is null)
            return;
        if (state.OwnerUserId != ownerUserId)
            throw new PhotoNotFoundException();

        await _photos.HardDeleteAsync(fileId, cancellationToken);
    }

    private async Task<byte[]> ReadCappedAsync(Stream content, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[CopyBufferSize];

        int read;
        while ((read = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > _options.MaxUploadBytes)
                throw new FileTooLargeException(_options.MaxUploadBytes);

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}
