using Domain;
using Services.Interfaces;

namespace PointsPerHourStrategyPlugin;

public class PointsPerHourStrategy : IRankingStrategy
{
    private const int ExtraPointsPerHour = 5;
    private const int StartHour = 9;
    private const int EndHour = 17;

    public string Name => "PointsPerHour";

    public List<PointTransaction> ComputePoints(IEnumerable<Visit> visits)
    {
        foreach (var visit in visits)
        {
            visit.AccountedForPoints = true;
        }

        return visits.Select(visit =>
            new PointTransaction
            {
                UserId = visit.UserId,
                Points = IsWithinExtraPointsHours(visit.EntryTime) ? ExtraPointsPerHour : 1,
                Reason = IsWithinExtraPointsHours(visit.EntryTime)
                    ? $"Visited during extra points hours ({StartHour}:00-{EndHour}:00)"
                    : "Visited outside extra points hours",
                RankingStrategyName = Name,
            })
            .ToList();
    }

    private bool IsWithinExtraPointsHours(DateTimeOffset dateTime)
    {
        var hour = dateTime.Hour;
        return hour >= StartHour && hour < EndHour;
    }
}
