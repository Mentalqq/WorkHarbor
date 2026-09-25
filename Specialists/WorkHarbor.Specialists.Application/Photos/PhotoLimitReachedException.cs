using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Photos;

public sealed class PhotoLimitReachedException()
    : Exception($"A profile holds at most {SpecialistPhotoEntity.MaxWorkPhotos} work photos.");
