namespace Domain;

public class AppSetting
{
    public Guid AppSettingId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
}
