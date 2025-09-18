using Services.Interfaces;

namespace Services.RankingStrategies;

public static class RankingStrategiesFactory
{
    public static IRankingStrategy GetStrategy(string strategyName) =>
        strategyName.ToLower() switch
        {
            "pointsperattraction" => new PointsPerAttractionStrategy(),
            "pointsperspecialevent" => new PointsPerSpecialEventStrategy(),
            "pointspercombo" => new PointsPerComboStrategy(),
            _ => throw new ArgumentException($"Strategy '{strategyName}' is not recognized.")
        };
}
