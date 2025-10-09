using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Stores;

public class AppSettingStore(SqlContext context) : IAppSettingStore
{
    public string? GetValue(string key)
    {
        var setting = context.AppSettings.FirstOrDefault(s => s.Key == key);
        return setting?.Value;
    }

    public void SetValue(string key, string value)
    {
        var setting = context.AppSettings.FirstOrDefault(s => s.Key == key);
        if (setting is null)
        {
            setting = new AppSetting
            {
                Key = key,
                Value = value
            };
            context.AppSettings.Add(setting);
        }
        else
        {
            setting.Value = value;
        }

        context.SaveChanges();
    }
}
