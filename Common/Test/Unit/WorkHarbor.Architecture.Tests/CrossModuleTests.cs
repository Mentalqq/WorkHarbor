using System.Reflection;
using System.Xml.Linq;
using WorkHarbor.Files.Api;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Domain.Entities;
using WorkHarbor.Files.Infrastructure.Persistence;
using WorkHarbor.Identity.Api.Auth;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Infrastructure.Persistence;
using WorkHarbor.Locations.Api;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Infrastructure.Persistence;
using WorkHarbor.Notifications.Api;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.Notifications.Infrastructure.Persistence;
using WorkHarbor.Specialists.Api;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Infrastructure.Persistence;

namespace WorkHarbor.Architecture.Tests;

// A module reaches another only through its .Contracts project. Anchors are typeof(): a rename breaks compilation, not the guard.
public class CrossModuleTests
{
    private const string ContractsSuffix = ".Contracts.csproj";

    private sealed record ModuleAssemblies(string Name, Assembly[] Internals);

    private static readonly ModuleAssemblies[] Modules =
    [
        new("Identity",
            [typeof(UserEntity).Assembly, typeof(PhoneSignInService).Assembly, typeof(IdentityModuleDbContext).Assembly, typeof(AuthController).Assembly]),
        new("Locations",
            [typeof(CityEntity).Assembly, typeof(CitySearchService).Assembly, typeof(LocationsModuleDbContext).Assembly, typeof(LocationsController).Assembly]),
        new("Specialists",
            [typeof(SpecialistProfileEntity).Assembly, typeof(SpecialistProfileService).Assembly, typeof(SpecialistsModuleDbContext).Assembly, typeof(SpecialistsController).Assembly]),
        new("Notifications",
            [typeof(NotificationPreferenceEntity).Assembly, typeof(NotificationPreferenceService).Assembly, typeof(NotificationsModuleDbContext).Assembly, typeof(NotificationPreferencesController).Assembly]),
        new("Files",
            [typeof(PublicPhotoEntity).Assembly, typeof(FileStorage).Assembly, typeof(FilesModuleDbContext).Assembly, typeof(FilesController).Assembly]),
    ];

    public static TheoryData<string> ModuleNames => new(Modules.Select(module => module.Name));

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_DoesNotReferenceAnotherModulesInternals(string moduleName)
    {
        var module = Modules.Single(m => m.Name == moduleName);
        var otherInternals = Modules.Where(m => m != module)
            .SelectMany(m => m.Internals)
            .Select(assembly => assembly.GetName().Name)
            .OfType<string>()
            .ToList();

        foreach (var assembly in module.Internals)
        {
            var referenced = assembly.GetReferencedAssemblies().Select(a => a.Name).OfType<string>().ToList();

            Assert.DoesNotContain(referenced, name => otherInternals.Contains(name));
        }
    }

    // An unused ProjectReference leaves no trace in the compiled assembly, so the project files are checked too.
    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void ModuleProjects_ReferenceOtherModulesOnlyThroughContracts(string moduleName)
    {
        var module = Modules.Single(m => m.Name == moduleName);
        var otherPrefixes = Modules.Where(m => m != module).Select(m => $"WorkHarbor.{m.Name}.").ToList();

        var separator = Path.DirectorySeparatorChar;
        var projects = new DirectoryInfo(Path.Combine(SolutionLocator.Root(), moduleName))
            .EnumerateFiles("*.csproj", SearchOption.AllDirectories)
            .Where(file => !file.FullName.Contains($"{separator}Test{separator}"))
            .Where(file => !file.Name.EndsWith(ContractsSuffix, StringComparison.Ordinal))
            .ToList();

        Assert.Equal(module.Internals.Length, projects.Count);

        foreach (var project in projects)
        {
            var references = XDocument.Load(project.FullName).Descendants("ProjectReference")
                .Select(e => (string?)e.Attribute("Include"))
                .OfType<string>()
                .Select(include => Path.GetFileName(include.Replace('\\', '/')));

            Assert.DoesNotContain(references, reference =>
                otherPrefixes.Any(prefix => reference.StartsWith(prefix, StringComparison.Ordinal))
                && !reference.EndsWith(ContractsSuffix, StringComparison.Ordinal));
        }
    }
}
