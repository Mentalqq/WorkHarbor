namespace WorkHarbor.Files.Contracts;

public interface IFileStorage
{
    Task<StoredFileInfo> SaveAsync(FilePurpose purpose, Guid ownerUserId, Stream content, CancellationToken cancellationToken);

    Task<FileContent?> OpenAsync(Guid fileId, FileVariant variant, CancellationToken cancellationToken);

    // Not found for a missing, foreign or wrong-purpose file; a conflict when it is already attached elsewhere.
    Task MarkAttachedAsync(FilePurpose purpose, Guid fileId, Guid ownerUserId, CancellationToken cancellationToken);

    // For the module that owns the attachment; the public endpoint deletes unattached files only.
    Task DeleteAsync(Guid fileId, Guid ownerUserId, CancellationToken cancellationToken);
}
