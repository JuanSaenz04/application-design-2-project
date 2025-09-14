using Domain;

namespace Services.Interfaces;

public interface IRankingStrategy
{
    IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits);
}
