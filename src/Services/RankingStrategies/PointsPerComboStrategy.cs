using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerComboStrategy : IRankingStrategy
{
    public IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits)
    {
        return new Dictionary<Guid, int>();
    }
}
