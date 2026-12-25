namespace WorkHarbor.Locations.Infrastructure.Tests.Geocoding;

internal sealed class ManualTimer(TimerCallback callback, object? state, TimeSpan dueTime) : ITimer
{
    private bool _disposed;

    public TimeSpan DueTime { get; } = dueTime;

    public void Fire()
    {
        if (!_disposed)
            callback(state);
    }

    public bool Change(TimeSpan dueTime, TimeSpan period) => !_disposed;

    public void Dispose() => _disposed = true;

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
