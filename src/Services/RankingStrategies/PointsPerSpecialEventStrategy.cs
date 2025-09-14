using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerSpecialEventStrategy : IRankingStrategy
{
    public IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits)
    {
        return visits
            .GroupBy(v => v.Visitor.UserId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(v => v.TicketUsed.PointMultipler));
    }
}
