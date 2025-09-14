using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Stores;

public class RankingStrategyStore(SqlContext context) : IRankingStrategyStore
{
    private const string StrategyKey = "RankingStrategy";

    public string GetActiveStrategyName()
    {
        var setting = context.AppSettings.FirstOrDefault(s => s.Key == StrategyKey);
        if (setting is null)
        {
            setting = new AppSetting
            {
                Key = StrategyKey,
                Value = "PointsPerAttraction"
            };
            context.AppSettings.Add(setting);
            context.SaveChanges();
        }

        return setting.Value!;
    }

    public void SetActiveStrategyName(string strategyName)
    {
        var setting = context.AppSettings.FirstOrDefault(s => s.Key == StrategyKey);
        if (setting is null)
        {
            setting = new AppSetting
            {
                Key = StrategyKey,
                Value = strategyName
            };
            context.AppSettings.Add(setting);
        }
        else
        {
            setting.Value = strategyName;
        }

        context.SaveChanges();
    }
}
