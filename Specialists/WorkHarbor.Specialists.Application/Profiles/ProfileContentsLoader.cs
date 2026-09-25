using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;

namespace WorkHarbor.Specialists.Application.Profiles;

public sealed class ProfileContentsLoader
{
    private readonly ISpecialistPhotoRepository _photos;
    private readonly ISpecialistTradeRepository _trades;
    private readonly ISpecialistServiceRepository _services;
    private readonly IAvailabilityRepository _windows;
    private readonly IPaymentMethodRepository _paymentMethods;

    public ProfileContentsLoader(
        ISpecialistPhotoRepository photos,
        ISpecialistTradeRepository trades,
        ISpecialistServiceRepository services,
        IAvailabilityRepository windows,
        IPaymentMethodRepository paymentMethods)
    {
        _photos = photos;
        _trades = trades;
        _services = services;
        _windows = windows;
        _paymentMethods = paymentMethods;
    }

    public async Task<ProfileContents> LoadAsync(Guid specialistProfileId, bool accountHasPhoto, CancellationToken cancellationToken) =>
        new(
            await _photos.ListByProfileAsync(specialistProfileId, cancellationToken),
            await _trades.ListTradeIdsAsync(specialistProfileId, cancellationToken),
            await _services.ListByProfileAsync(specialistProfileId, cancellationToken),
            await _windows.ListByProfileAsync(specialistProfileId, cancellationToken),
            await _paymentMethods.ListMethodsAsync(specialistProfileId, cancellationToken),
            accountHasPhoto);
}
