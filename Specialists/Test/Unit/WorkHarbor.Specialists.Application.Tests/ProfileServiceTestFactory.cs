using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

internal static class ProfileServiceTestFactory
{
    public static IAvailabilityRepository EmptyWindows()
    {
        var windows = Substitute.For<IAvailabilityRepository>();
        windows.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        return windows;
    }

    public static IPaymentMethodRepository EmptyMethods()
    {
        var methods = Substitute.For<IPaymentMethodRepository>();
        methods.ListMethodsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        return methods;
    }

    public static SpecialistProfileReader CreateReader(
        ISpecialistProfileRepository profiles,
        ISpecialistTradeRepository trades,
        ISpecialistServiceRepository services,
        ISpecialistsUnitOfWork unitOfWork,
        SpecialistProfileEntity profile) =>
        CreateReader(profiles, trades, services, EmptyWindows(), EmptyMethods(), unitOfWork, profile);

    public static SpecialistProfileReader CreateReader(
        ISpecialistProfileRepository profiles,
        ISpecialistTradeRepository trades,
        ISpecialistServiceRepository services,
        IAvailabilityRepository windows,
        IPaymentMethodRepository methods,
        ISpecialistsUnitOfWork unitOfWork,
        SpecialistProfileEntity profile)
    {
        var photos = Substitute.For<ISpecialistPhotoRepository>();
        photos.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);

        var accounts = Substitute.For<IAccountLookup>();
        accounts.FindAsync(profile.UserId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(profile.UserId, "Ann Lee", IsSpecialist: true, HasPhoto: true));

        var locations = Substitute.For<ILocationLookup>();
        locations.FindCityAsync(profile.CityId, Arg.Any<CancellationToken>()).Returns(new LocationLookupResult(
            profile.CityId, "Lviv", Guid.CreateVersion7(), "Lviv Oblast", Guid.CreateVersion7(), "Ukraine", "UA", "Europe/Kyiv", "UAH"));

        var loader = new ProfileContentsLoader(photos, trades, services, windows, methods);
        return new SpecialistProfileReader(profiles, loader, accounts, locations);
    }
}
