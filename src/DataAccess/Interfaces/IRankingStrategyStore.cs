namespace DataAccess.Interfaces;

public interface IRankingStrategyStore
{
    string GetActiveStrategyName();
    void SetActiveStrategyName(string strategyName);
}
