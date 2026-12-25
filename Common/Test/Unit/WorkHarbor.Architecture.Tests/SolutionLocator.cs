namespace WorkHarbor.Architecture.Tests;

internal static class SolutionLocator
{
    private const string SolutionFile = "WorkHarbor.slnx";

    public static string Root()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFile)))
                return directory.FullName;
        }

        throw new InvalidOperationException($"{SolutionFile} not found above the test output directory.");
    }
}
