namespace Services.Interfaces;

public interface IRankingStrategyProvider
{
    IRankingStrategy GetActiveStrategy();
    void SetActiveStrategy(string strategyName);
}
