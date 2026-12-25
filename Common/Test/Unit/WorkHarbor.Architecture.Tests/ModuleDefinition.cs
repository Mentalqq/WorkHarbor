using System.Reflection;

namespace WorkHarbor.Architecture.Tests;

internal sealed record ModuleDefinition(
    string Name,
    Assembly Domain,
    Assembly Application,
    Assembly Infrastructure,
    Assembly Api,
    Assembly? Contracts)
{
    public IReadOnlyList<Assembly> Internals => [Domain, Application, Infrastructure, Api];
}
