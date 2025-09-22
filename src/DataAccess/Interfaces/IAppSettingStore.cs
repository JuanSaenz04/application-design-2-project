namespace DataAccess.Interfaces;

public interface IAppSettingStore
{
    string? GetValue(string key);
    void SetValue(string key, string value);
}
