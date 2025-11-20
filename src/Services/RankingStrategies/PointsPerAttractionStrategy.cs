using Domain;
using Domain.Enums;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerAttractionStrategy : IRankingStrategy
{
    public string Name => "PointsPerAttraction";
    public List<PointTransaction> ComputePoints(IEnumerable<Visit> visits)
    {
        foreach (var visit in visits)
        {
            visit.AccountedForPoints = true;
        }

        return visits
            .Select(v => new PointTransaction
            {
                UserId = v.Visitor.UserId,
                Points = v.AttractionVisited.Type switch
                {
                    AttractionType.RollerCoaster => 20,
                    AttractionType.InteractiveZone => 15,
                    AttractionType.Simulator => 10,
                    AttractionType.Show => 5,
                    _ => 0
                },
                Reason = $"Visited {v.AttractionVisited.Name} ({v.AttractionVisited.Type})",
                RankingStrategyName = Name,
            })
            .ToList();
    }
}
