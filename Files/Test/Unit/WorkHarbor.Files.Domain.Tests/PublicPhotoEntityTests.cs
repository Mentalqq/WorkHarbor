using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Domain.Entities;
using WorkHarbor.Files.Domain.Exceptions;

namespace WorkHarbor.Files.Domain.Tests;

public class PublicPhotoEntityTests
{
    private static readonly Guid Owner = Guid.NewGuid();
    private static readonly byte[] Content = [1, 2, 3, 4, 5];
    private static readonly byte[] Thumbnail = [9, 9];

    [Fact]
    public void Create_ValidInput_StartsUnattachedWithWebpAndContentSize()
    {
        var photo = PublicPhotoEntity.Create(Owner, FilePurpose.WorkPhoto, Content, Thumbnail);

        Assert.NotEqual(Guid.Empty, photo.Id);
        Assert.Equal(Owner, photo.OwnerUserId);
        Assert.Equal(FilePurpose.WorkPhoto, photo.Purpose);
        Assert.Equal("image/webp", photo.ContentType);
        Assert.Equal(Content.Length, photo.Size);
        Assert.Equal(Content, photo.Content);
        Assert.Equal(Thumbnail, photo.Thumbnail);
        Assert.False(photo.IsAttached);
    }

    [Fact]
    public void Create_EmptyOwner_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => PublicPhotoEntity.Create(Guid.Empty, FilePurpose.ProfilePhoto, Content, Thumbnail));
    }

    [Fact]
    public void Create_UnknownPurpose_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => PublicPhotoEntity.Create(Owner, (FilePurpose)99, Content, Thumbnail));
    }

    [Fact]
    public void Create_EmptyContent_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => PublicPhotoEntity.Create(Owner, FilePurpose.ProfilePhoto, [], Thumbnail));
    }

    [Fact]
    public void Create_EmptyThumbnail_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => PublicPhotoEntity.Create(Owner, FilePurpose.ProfilePhoto, Content, []));
    }
}
