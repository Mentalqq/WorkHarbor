using System.Threading.Channels;

namespace WorkHarbor.Locations.Infrastructure.Tests.Geocoding;

internal sealed class ManualTimeProvider : TimeProvider
{
    private readonly Channel<ManualTimer> _timers = Channel.CreateUnbounded<ManualTimer>();
    private long _timestamp;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => Interlocked.Read(ref _timestamp);

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(callback, state, dueTime);
        _timers.Writer.TryWrite(timer);

        return timer;
    }

    // Waits for the next delay to start, moves the clock past it and fires it.
    public async Task ElapseNextDelayAsync()
    {
        var timer = await _timers.Reader.ReadAsync();
        Interlocked.Add(ref _timestamp, timer.DueTime.Ticks);
        timer.Fire();
    }
}
