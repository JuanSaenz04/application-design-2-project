using DataAccess.Interfaces;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class RankingStrategyProvider(IRankingStrategyStore rankingStrategyStore) : IRankingStrategyProvider
{
    public IRankingStrategy GetActiveStrategy()
    {
        var strategyName = rankingStrategyStore.GetActiveStrategyName();
        return RankingStrategiesFactory.GetStrategy(strategyName);
    }

    public void SetActiveStrategy(string strategyName)
    {
        RankingStrategiesFactory.GetStrategy(strategyName);
        rankingStrategyStore.SetActiveStrategyName(strategyName);
    }
}
