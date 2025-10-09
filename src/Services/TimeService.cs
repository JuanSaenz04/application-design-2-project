using DataAccess.Interfaces;
using Services.Interfaces;

namespace Services;

public class TimeService(IAppSettingStore appSettingStore) : ITimeService
{
    private readonly IAppSettingStore _appSettingStore = appSettingStore;
    private const string TimeSettingKey = "CurrentTime";

    public DateTimeOffset CurrentTime => GetTimeFromSettings();

    public void SetCurrentTime(DateTimeOffset newTime)
    {
        _appSettingStore.SetValue(TimeSettingKey, newTime.ToString());
    }

    private DateTimeOffset GetTimeFromSettings()
    {
        var storedTime = _appSettingStore.GetValue(TimeSettingKey);
        if (DateTimeOffset.TryParse(storedTime, out var parsedTime))
        {
            return parsedTime;
        }

        return DateTimeOffset.Now;
    }
}
