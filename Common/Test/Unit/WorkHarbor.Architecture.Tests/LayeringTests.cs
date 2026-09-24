using System.Reflection;
using System.Xml.Linq;
using NetArchTest.Rules;
using WorkHarbor.Identity.Api.Auth;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Infrastructure.Persistence;

namespace WorkHarbor.Architecture.Tests;

// Every anchor is a typeof(): renaming a project breaks compilation here instead of silently disabling the rule.
public class LayeringTests
{
    private const string Identity = "WorkHarbor.Identity";

    private static readonly Assembly Domain = typeof(UserEntity).Assembly;
    private static readonly Assembly Application = typeof(PhoneSignInService).Assembly;
    private static readonly Assembly Infrastructure = typeof(IdentityModuleDbContext).Assembly;
    private static readonly Assembly Api = typeof(AuthController).Assembly;

    public static TheoryData<string, Assembly> InnerLayers => new()
    {
        { "Identity.Domain", Domain },
        { "Identity.Application", Application },
    };

    [Fact]
    public void Domain_DoesNotDependOnApplicationInfrastructureOrApi()
    {
        AssertNoDependency(Domain, $"{Identity}.Application");
        AssertNoDependency(Domain, $"{Identity}.Infrastructure");
        AssertNoDependency(Domain, $"{Identity}.Api");
    }

    [Fact]
    public void Application_DoesNotDependOnInfrastructureOrApi()
    {
        AssertNoDependency(Application, $"{Identity}.Infrastructure");
        AssertNoDependency(Application, $"{Identity}.Api");
    }

    [Fact]
    public void Infrastructure_DoesNotDependOnApi()
    {
        AssertNoDependency(Infrastructure, $"{Identity}.Api");
    }

    [Fact]
    public void Api_DoesNotDependOnInfrastructure()
    {
        AssertNoDependency(Api, $"{Identity}.Infrastructure");
        Assert.DoesNotContain(
            Api.GetReferencedAssemblies(), reference => reference.Name == Infrastructure.GetName().Name);
    }

    // An unused ProjectReference leaves no trace in the compiled assembly, so the project file is checked too.
    [Fact]
    public void ApiProject_DoesNotReferenceTheInfrastructureProject()
    {
        var apiProject = Path.Combine(
            SolutionLocator.Root(), "Identity", $"{Identity}.Api", $"{Identity}.Api.csproj");

        var references = XDocument.Load(apiProject).Descendants("ProjectReference")
            .Select(e => (string?)e.Attribute("Include"))
            .OfType<string>();

        Assert.DoesNotContain(references, include => include.Contains(".Infrastructure", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(InnerLayers))]
    public void InnerLayers_DoNotDependOnEfCore(string name, Assembly assembly)
    {
        AssertNoDependency(assembly, "Microsoft.EntityFrameworkCore", name);
    }

    [Theory]
    [MemberData(nameof(InnerLayers))]
    public void InnerLayers_DoNotDependOnAspNetCore(string name, Assembly assembly)
    {
        AssertNoDependency(assembly, "Microsoft.AspNetCore", name);
    }

    [Fact]
    public void Domain_HasNoValidationOrPersistenceFrameworkDependency()
    {
        AssertNoDependency(Domain, "FluentValidation");
        AssertNoDependency(Domain, "Microsoft.Data");
    }

    [Fact]
    public void Api_DoesNotReachIntoEfCore()
    {
        AssertNoDependency(Api, "Microsoft.EntityFrameworkCore");
    }

    private static void AssertNoDependency(Assembly assembly, string forbiddenNamespace, string? label = null)
    {
        var result = Types.InAssembly(assembly).ShouldNot().HaveDependencyOn(forbiddenNamespace).GetResult();

        Assert.True(
            result.IsSuccessful,
            $"{label ?? assembly.GetName().Name} must not depend on {forbiddenNamespace}: "
            + (result.FailingTypeNames is { } names ? string.Join(", ", names) : "no type names reported"));
    }
}
