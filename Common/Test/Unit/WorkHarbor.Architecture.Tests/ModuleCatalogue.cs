using WorkHarbor.Bookings.Api;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Contracts;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Infrastructure.Persistence;
using WorkHarbor.Files.Api;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Files.Domain.Entities;
using WorkHarbor.Files.Infrastructure.Persistence;
using WorkHarbor.Identity.Api.Auth;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Infrastructure.Persistence;
using WorkHarbor.Locations.Api;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Infrastructure.Persistence;
using WorkHarbor.Messages.Api;
using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.Messages.Domain.Entities;
using WorkHarbor.Messages.Infrastructure.Persistence;
using WorkHarbor.Notifications.Api;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.Notifications.Infrastructure.Persistence;
using WorkHarbor.Specialists.Api;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Contracts;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Infrastructure.Persistence;

namespace WorkHarbor.Architecture.Tests;

// Anchors are typeof(): renaming a project breaks compilation here instead of silently disabling a rule.
internal static class ModuleCatalogue
{
    public static readonly IReadOnlyList<ModuleDefinition> Modules =
    [
        new("Identity",
            typeof(UserEntity).Assembly,
            typeof(PhoneSignInService).Assembly,
            typeof(IdentityModuleDbContext).Assembly,
            typeof(AuthController).Assembly,
            typeof(IAccountLookup).Assembly),
        new("Locations",
            typeof(CityEntity).Assembly,
            typeof(CitySearchService).Assembly,
            typeof(LocationsModuleDbContext).Assembly,
            typeof(LocationsController).Assembly,
            typeof(ILocationLookup).Assembly),
        new("Specialists",
            typeof(SpecialistProfileEntity).Assembly,
            typeof(SpecialistProfileService).Assembly,
            typeof(SpecialistsModuleDbContext).Assembly,
            typeof(SpecialistsController).Assembly,
            typeof(ISpecialistLookup).Assembly),
        new("Files",
            typeof(PublicPhotoEntity).Assembly,
            typeof(FileStorage).Assembly,
            typeof(FilesModuleDbContext).Assembly,
            typeof(FilesController).Assembly,
            typeof(IFileStorage).Assembly),
        new("Notifications",
            typeof(NotificationPreferenceEntity).Assembly,
            typeof(NotificationPreferenceService).Assembly,
            typeof(NotificationsModuleDbContext).Assembly,
            typeof(NotificationPreferencesController).Assembly,
            Contracts: null),
        new("Bookings",
            typeof(BookingEntity).Assembly,
            typeof(BookingCreationService).Assembly,
            typeof(BookingsModuleDbContext).Assembly,
            typeof(BookingsController).Assembly,
            typeof(IBookingLookup).Assembly),
        new("Messages",
            typeof(ConversationEntity).Assembly,
            typeof(MessageSendingService).Assembly,
            typeof(MessagesModuleDbContext).Assembly,
            typeof(ConversationsController).Assembly,
            Contracts: null),
    ];

    public static TheoryData<string> Names => new(Modules.Select(module => module.Name));

    public static ModuleDefinition Get(string name) => Modules.Single(module => module.Name == name);
}
