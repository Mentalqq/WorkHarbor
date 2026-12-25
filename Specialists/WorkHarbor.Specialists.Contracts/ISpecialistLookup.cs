namespace WorkHarbor.Specialists.Contracts;

// specialistId is the profile id, never the user id.
public interface ISpecialistLookup
{
    Task<SpecialistLookupResult?> FindAsync(Guid specialistId, CancellationToken cancellationToken);

    Task<SpecialistLookupResult?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<SpecialistServiceLookupResult?> FindServiceAsync(Guid specialistId, Guid serviceId, CancellationToken cancellationToken);

    // Clipped to the specialist's local day; empty for an unknown specialist.
    Task<IReadOnlyList<WorkingInterval>> GetWorkingIntervalsAsync(Guid specialistId, DateOnly localDate, CancellationToken cancellationToken);
}
