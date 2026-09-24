using System.Reflection;
using System.Xml.Linq;
using WorkHarbor.Identity.Api.Auth;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Infrastructure.Persistence;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Architecture.Tests;

// MediatR and AutoMapper are commercial in current majors; FluentAssertions is commercial from v8. See csharp-code-principles.md.
public class BannedDependencyTests
{
    private static readonly string[] BannedPackages = ["MediatR", "AutoMapper", "FluentAssertions"];

    private static readonly Assembly[] ProductionAssemblies =
    [
        typeof(BaseEntity).Assembly,
        typeof(UtcDateTimeConverter).Assembly,
        typeof(ApplicationBuilderExtensions).Assembly,
        typeof(UserEntity).Assembly,
        typeof(PhoneSignInService).Assembly,
        typeof(IdentityModuleDbContext).Assembly,
        typeof(AuthController).Assembly,
    ];

    [Fact]
    public void ProductionAssemblies_DoNotReferenceBannedLibraries()
    {
        foreach (var assembly in ProductionAssemblies)
        {
            var referenced = assembly.GetReferencedAssemblies().Select(a => a.Name).OfType<string>().ToList();

            foreach (var banned in BannedPackages)
                Assert.DoesNotContain(referenced, name => name.StartsWith(banned, StringComparison.OrdinalIgnoreCase));
        }
    }

    // Test projects are not loadable from here, so their package references are read from the csproj files.
    [Fact]
    public void EveryProject_DeclaresNoBannedPackageReference()
    {
        var projects = FindProjects(new DirectoryInfo(SolutionLocator.Root())).ToList();

        Assert.True(projects.Count >= 10, $"Expected the whole solution, found {projects.Count} projects.");

        foreach (var project in projects)
        {
            var packages = XDocument.Load(project).Descendants("PackageReference")
                .Select(e => (string?)e.Attribute("Include"))
                .OfType<string>();

            foreach (var banned in BannedPackages)
                Assert.DoesNotContain(packages, id => id.StartsWith(banned, StringComparison.OrdinalIgnoreCase));
        }
    }

    // App/ is the Expo client: its node_modules is huge and holds no .NET projects.
    private static readonly HashSet<string> SkippedDirectories = ["App", "node_modules", "bin", "obj", ".git", ".vs"];

    private static IEnumerable<string> FindProjects(DirectoryInfo directory)
    {
        foreach (var project in directory.EnumerateFiles("*.csproj"))
            yield return project.FullName;

        foreach (var child in directory.EnumerateDirectories().Where(d => !SkippedDirectories.Contains(d.Name)))
        {
            foreach (var project in FindProjects(child))
                yield return project;
        }
    }
}
