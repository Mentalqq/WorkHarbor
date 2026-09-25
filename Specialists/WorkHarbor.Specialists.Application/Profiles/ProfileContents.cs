using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Profiles;

public sealed record ProfileContents(
    IReadOnlyList<SpecialistPhotoEntity> Photos,
    IReadOnlyList<Guid> TradeIds,
    IReadOnlyList<ProfileServiceItem> Services,
    IReadOnlyList<AvailabilityWindowEntity> Windows,
    IReadOnlyList<PaymentMethod> PaymentMethods,
    bool AccountHasPhoto)
{
    public static ProfileContents Empty(bool accountHasPhoto) => new([], [], [], [], [], accountHasPhoto);
}
