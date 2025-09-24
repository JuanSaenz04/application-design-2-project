using DataAccess.Interfaces;
using Services.Interfaces;

namespace Services;

public class TimeService : ITimeService
{
    private readonly IAppSettingStore _appSettingStore;
    private readonly TimeProvider _timeProvider;
    private const string TimeSettingKey = "CurrentTime";

    public TimeService(IAppSettingStore appSettingStore)
    {
        _timeProvider = TimeProvider.System;
        _appSettingStore = appSettingStore;
    }

    public TimeService(IAppSettingStore appSettingStore, TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        _appSettingStore = appSettingStore;
    }

    public DateTimeOffset CurrentTime => _timeProvider.GetUtcNow().Add(GetTimeOffsetFromSettings());

    public void SetCurrentTime(DateTimeOffset newTime)
    {
        var desiredUtc = newTime.ToUniversalTime();
        var nowUtc = _timeProvider.GetUtcNow();
        var timeOffset = desiredUtc - nowUtc;
        _appSettingStore.SetValue(TimeSettingKey, timeOffset.ToString());
    }

    private TimeSpan GetTimeOffsetFromSettings()
    {
        var storedTime = _appSettingStore.GetValue(TimeSettingKey);
        if (TimeSpan.TryParse(storedTime, out var parsedTime))
        {
            return parsedTime;
        }

        _appSettingStore.SetValue(TimeSettingKey, TimeSpan.Zero.ToString());
        return TimeSpan.Zero;
    }
}
