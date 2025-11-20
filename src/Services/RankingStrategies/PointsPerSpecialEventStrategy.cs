using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerSpecialEventStrategy : IRankingStrategy
{
    public string Name => "PointsPerSpecialEvent";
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
                Points = v.TicketUsed.PointMultipler(v.AttractionVisited),
                Reason = $"Visited {v.AttractionVisited.Name} ({v.AttractionVisited.Type}). Extra points for special event!",
                RankingStrategyName = Name,
            })
            .ToList();
    }
}
