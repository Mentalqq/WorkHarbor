using System.Reflection;
using System.Xml.Linq;
using NetArchTest.Rules;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Architecture.Tests;

public class LayeringTests
{
    public static TheoryData<string> ModuleNames => ModuleCatalogue.Names;

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Domain_DoesNotDependOnApplicationInfrastructureOrApi(string moduleName)
    {
        var domain = ModuleCatalogue.Get(moduleName).Domain;

        AssertNoDependency(domain, $"WorkHarbor.{moduleName}.Application");
        AssertNoDependency(domain, $"WorkHarbor.{moduleName}.Infrastructure");
        AssertNoDependency(domain, $"WorkHarbor.{moduleName}.Api");
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Application_DoesNotDependOnInfrastructureOrApi(string moduleName)
    {
        var application = ModuleCatalogue.Get(moduleName).Application;

        AssertNoDependency(application, $"WorkHarbor.{moduleName}.Infrastructure");
        AssertNoDependency(application, $"WorkHarbor.{moduleName}.Api");
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Infrastructure_DoesNotDependOnApi(string moduleName)
    {
        AssertNoDependency(ModuleCatalogue.Get(moduleName).Infrastructure, $"WorkHarbor.{moduleName}.Api");
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Api_DoesNotDependOnInfrastructure(string moduleName)
    {
        var module = ModuleCatalogue.Get(moduleName);

        AssertNoDependency(module.Api, $"WorkHarbor.{moduleName}.Infrastructure");
        Assert.DoesNotContain(
            module.Api.GetReferencedAssemblies(), reference => reference.Name == module.Infrastructure.GetName().Name);
    }

    // An unused ProjectReference leaves no trace in the compiled assembly, so the project file is checked too.
    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void ApiProject_DoesNotReferenceTheInfrastructureProject(string moduleName)
    {
        var apiName = $"WorkHarbor.{moduleName}.Api";
        var apiProject = Path.Combine(SolutionLocator.Root(), moduleName, apiName, $"{apiName}.csproj");

        var references = XDocument.Load(apiProject).Descendants("ProjectReference")
            .Select(e => (string?)e.Attribute("Include"))
            .OfType<string>();

        Assert.DoesNotContain(references, include => include.Contains(".Infrastructure", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void InnerLayers_DoNotDependOnEfCoreOrAspNetCore(string moduleName)
    {
        var module = ModuleCatalogue.Get(moduleName);

        foreach (var assembly in new[] { module.Domain, module.Application })
        {
            AssertNoDependency(assembly, "Microsoft.EntityFrameworkCore");
            AssertNoDependency(assembly, "Microsoft.AspNetCore");
        }
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Domain_HasNoValidationOrPersistenceFrameworkDependency(string moduleName)
    {
        var domain = ModuleCatalogue.Get(moduleName).Domain;

        AssertNoDependency(domain, "FluentValidation");
        AssertNoDependency(domain, "Microsoft.Data");
    }

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Api_DoesNotReachIntoEfCore(string moduleName)
    {
        AssertNoDependency(ModuleCatalogue.Get(moduleName).Api, "Microsoft.EntityFrameworkCore");
    }

    [Fact]
    public void SharedKernel_DependsOnNoFrameworkOrOtherWorkHarborProject()
    {
        var kernel = typeof(BaseEntity).Assembly;

        AssertNoDependency(kernel, "Microsoft.EntityFrameworkCore");
        AssertNoDependency(kernel, "Microsoft.AspNetCore");
        AssertNoDependency(kernel, "FluentValidation");
        Assert.DoesNotContain(
            kernel.GetReferencedAssemblies(),
            reference => reference.Name is { } name && name.StartsWith("WorkHarbor.", StringComparison.Ordinal));
    }

    private static void AssertNoDependency(Assembly assembly, string forbiddenNamespace)
    {
        var result = Types.InAssembly(assembly).ShouldNot().HaveDependencyOn(forbiddenNamespace).GetResult();

        Assert.True(
            result.IsSuccessful,
            $"{assembly.GetName().Name} must not depend on {forbiddenNamespace}: "
            + (result.FailingTypeNames is { } names ? string.Join(", ", names) : "no type names reported"));
    }
}
