using DataAccess.Interfaces;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class RankingStrategyProvider(IAppSettingStore appSettingStore) : IRankingStrategyProvider
{
    private const string ActiveStrategyKey = "ActiveRankingStrategy";
    private const string DefaultStrategyName = "PointsPerAttraction";

    public IRankingStrategy GetActiveStrategy()
    {
        var strategyName = appSettingStore.GetValue(ActiveStrategyKey);
        if (string.IsNullOrEmpty(strategyName))
        {
            strategyName = DefaultStrategyName;
            appSettingStore.SetValue(ActiveStrategyKey, strategyName);
        }

        return RankingStrategiesFactory.GetStrategy(strategyName);
    }

    public void SetActiveStrategy(string strategyName)
    {
        RankingStrategiesFactory.GetStrategy(strategyName);
        appSettingStore.SetValue(ActiveStrategyKey, strategyName);
    }
}
