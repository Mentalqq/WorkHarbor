using System.Xml.Linq;

namespace WorkHarbor.Architecture.Tests;

// A module reaches another only through its .Contracts project.
public class CrossModuleTests
{
    private const string ContractsSuffix = ".Contracts.csproj";

    public static TheoryData<string> ModuleNames => ModuleCatalogue.Names;

    [Theory]
    [MemberData(nameof(ModuleNames))]
    public void Module_DoesNotReferenceAnotherModulesInternals(string moduleName)
    {
        var module = ModuleCatalogue.Get(moduleName);
        var otherInternals = ModuleCatalogue.Modules.Where(m => m != module)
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
        var module = ModuleCatalogue.Get(moduleName);
        var otherPrefixes = ModuleCatalogue.Modules.Where(m => m != module).Select(m => $"WorkHarbor.{m.Name}.").ToList();

        var separator = Path.DirectorySeparatorChar;
        var projects = new DirectoryInfo(Path.Combine(SolutionLocator.Root(), moduleName))
            .EnumerateFiles("*.csproj", SearchOption.AllDirectories)
            .Where(file => !file.FullName.Contains($"{separator}Test{separator}"))
            .Where(file => !file.Name.EndsWith(ContractsSuffix, StringComparison.Ordinal))
            .ToList();

        Assert.Equal(module.Internals.Count, projects.Count);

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
