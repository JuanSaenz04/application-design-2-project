using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerAttractionStrategy : IRankingStrategy
{
    public string Name => "PointsPerAttraction";
    public IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits)
    {
        foreach (var visit in visits)
        {
            visit.AccountedForPoints = true;
        }

        return visits
            .GroupBy(v => v.Visitor.UserId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(v => v.AttractionVisited.Type switch
                {
                    AttractionType.RollerCoaster => 20,
                    AttractionType.InteractiveZone => 15,
                    AttractionType.Simulator => 10,
                    AttractionType.Show => 5,
                    _ => 0
                }));
    }
}
