using DataAccess.Interfaces;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class RankingStrategyProvider(IAppSettingStore appSettingStore, IRankingStrategyRegistry strategyRegistry) : IRankingStrategyProvider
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

        return strategyRegistry.GetStrategy(strategyName);
    }

    public void SetActiveStrategy(string strategyName)
    {
        strategyRegistry.GetStrategy(strategyName);
        appSettingStore.SetValue(ActiveStrategyKey, strategyName);
    }
}
