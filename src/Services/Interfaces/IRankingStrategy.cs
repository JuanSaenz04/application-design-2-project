using Domain;

namespace Services.Interfaces;

public interface IRankingStrategy
{
    string Name { get; }
    IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits);
}
