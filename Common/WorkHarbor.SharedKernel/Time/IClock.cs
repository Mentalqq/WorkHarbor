namespace WorkHarbor.SharedKernel.Time;

public interface IClock
{
    DateTime UtcNow { get; }
}
