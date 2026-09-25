namespace WorkHarbor.Specialists.Application.Profiles;

public sealed class ProfileIncompleteException(IReadOnlyList<string> missingSteps)
    : Exception($"Complete these steps first: {string.Join(", ", missingSteps)}.")
{
    public IReadOnlyList<string> MissingSteps { get; } = missingSteps;
}
