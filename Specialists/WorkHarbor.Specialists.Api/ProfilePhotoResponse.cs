using WorkHarbor.Specialists.Application.Photos;

namespace WorkHarbor.Specialists.Api;

public sealed record ProfilePhotoResponse(Guid FileId, int Position)
{
    public static ProfilePhotoResponse From(ProfilePhoto photo) => new(photo.FileId, photo.Position);
}
