using WorkHarbor.Files.Contracts;
using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Files.Domain.Entities;

public sealed class PublicPhotoEntity : BaseEntity
{
    public const string WebpContentType = "image/webp";

    public Guid OwnerUserId { get; private set; }

    public FilePurpose Purpose { get; private set; }

    public string ContentType { get; private set; }

    public int Size { get; private set; }

    public byte[] Content { get; private set; }

    public byte[] Thumbnail { get; private set; }

    public bool IsAttached { get; private set; }

    private PublicPhotoEntity(
        Guid ownerUserId, FilePurpose purpose, string contentType, int size, byte[] content, byte[] thumbnail, bool isAttached)
    {
        OwnerUserId = ownerUserId;
        Purpose = purpose;
        ContentType = contentType;
        Size = size;
        Content = content;
        Thumbnail = thumbnail;
        IsAttached = isAttached;
    }

    public static PublicPhotoEntity Create(Guid ownerUserId, FilePurpose purpose, byte[] content, byte[] thumbnail)
    {
        if (ownerUserId == Guid.Empty)
            throw new DomainRuleViolationException("A photo belongs to an account.");
        if (!Enum.IsDefined(purpose))
            throw new DomainRuleViolationException("Unknown photo purpose.");
        if (content.Length == 0)
            throw new DomainRuleViolationException("Photo content is required.");
        if (thumbnail.Length == 0)
            throw new DomainRuleViolationException("Photo thumbnail is required.");

        return new PublicPhotoEntity(
            ownerUserId, purpose, WebpContentType, content.Length, content, thumbnail, isAttached: false);
    }
}
