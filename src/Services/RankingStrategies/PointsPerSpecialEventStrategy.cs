using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerSpecialEventStrategy : IRankingStrategy
{
    public string Name => "PointsPerSpecialEvent";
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
                g => g.Sum(v => v.TicketUsed.PointMultipler(v.AttractionVisited)));
    }
}
