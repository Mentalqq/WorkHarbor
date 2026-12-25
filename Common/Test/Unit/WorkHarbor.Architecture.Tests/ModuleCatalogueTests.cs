namespace WorkHarbor.Architecture.Tests;

public class ModuleCatalogueTests
{
    [Fact]
    public void Catalogue_ListsEveryModuleFolderOnDisk()
    {
        var onDisk = new DirectoryInfo(SolutionLocator.Root()).EnumerateDirectories()
            .Where(folder => File.Exists(Path.Combine(
                folder.FullName, $"WorkHarbor.{folder.Name}.Domain", $"WorkHarbor.{folder.Name}.Domain.csproj")))
            .Select(folder => folder.Name)
            .Order(StringComparer.Ordinal);

        Assert.Equal(onDisk, ModuleCatalogue.Modules.Select(module => module.Name).Order(StringComparer.Ordinal));
    }
}
