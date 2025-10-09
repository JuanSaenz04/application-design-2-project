namespace Services.Interfaces;

public interface IRankingStrategyRegistry
{
    IEnumerable<string> GetAllStrategyNames();

    IRankingStrategy GetStrategy(string strategyName);
}
