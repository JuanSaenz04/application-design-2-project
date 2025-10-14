using Domain;

namespace Services.Interfaces;

public interface IRankingStrategy
{
    string Name { get; }
    List<PointTransaction> ComputePoints(IEnumerable<Visit> visits);
}
