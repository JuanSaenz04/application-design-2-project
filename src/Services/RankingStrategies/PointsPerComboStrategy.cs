using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerComboStrategy : IRankingStrategy
{
    public IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits)
    {
        throw new NotImplementedException();
    }
}
