using Services.Interfaces;

namespace Services;

public class TimeService : ITimeService
{
    private readonly TimeProvider _timeProvider;
    private TimeSpan _timeOffset = TimeSpan.Zero;

    public TimeService()
    {
        _timeProvider = TimeProvider.System;
    }

    public TimeService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public DateTimeOffset CurrentTime => _timeProvider.GetUtcNow().Add(_timeOffset);

    public void SetCurrentTime(DateTimeOffset newTime)
    {
        var desiredUtc = newTime.ToUniversalTime();
        var nowUtc = _timeProvider.GetUtcNow();
        _timeOffset = desiredUtc - nowUtc;
    }

    public void Reset() => _timeOffset = TimeSpan.Zero;
}
