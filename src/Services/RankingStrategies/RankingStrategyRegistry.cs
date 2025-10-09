using Services.Exceptions;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class RankingStrategyRegistry(IEnumerable<IRankingStrategy> strategies) : IRankingStrategyRegistry
{
    private readonly IReadOnlyDictionary<string, IRankingStrategy> _strategies = strategies.ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> GetAllStrategyNames() => _strategies.Keys;

    public IRankingStrategy GetStrategy(string strategyName)
    {
        if (_strategies.TryGetValue(strategyName, out var strategy))
        {
            return strategy;
        }

        throw new InvalidStrategyNameException(strategyName);
    }
}
