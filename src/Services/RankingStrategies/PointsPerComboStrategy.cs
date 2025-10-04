using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerComboStrategy : IRankingStrategy
{
    private readonly TimeSpan _windowLength;
    private readonly int _bonusPoints;

    public string Name => "PointsPerCombo";
    public PointsPerComboStrategy()
    {
        _windowLength = TimeSpan.FromMinutes(20);
        _bonusPoints = 5;
    }

    public IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits)
    {
        var pointsPerUser = new Dictionary<Guid, int>();

        if (!visits.Any())
        {
            return pointsPerUser;
        }

        var usersId = visits.Select(v => v.Visitor.UserId).Distinct();

        foreach (var userId in usersId)
        {
            var usedVisitsIds = new HashSet<Guid>();
            var allVisits = visits
                .Where(v => v.Visitor.UserId == userId)
                .OrderBy(v => v.EntryTime)
                .ToList();

            var points = CalculatePointsOfUserGreedy(allVisits, usedVisitsIds);
            pointsPerUser[userId] = points;

            foreach (var visit in allVisits)
            {
                if (usedVisitsIds.Contains(visit.VisitId))
                {
                    visit.AccountedForPoints = true;
                }

                var lastEntryTime = allVisits.Last().EntryTime;
                if (visit.EntryTime + _windowLength < lastEntryTime)
                {
                    // If visit can't be part of any combo, it should be marked as accounted for points
                    visit.AccountedForPoints = true;
                }
            }
        }

        return pointsPerUser;
    }

    private int CalculatePointsOfUserGreedy(List<Visit> userVisits, HashSet<Guid> usedVisitsIds)
    {
        var totalPoints = 0;

        for (var i = 0; i < userVisits.Count; i++)
        {
            var startVisit = userVisits[i];

            if (usedVisitsIds.Contains(startVisit.VisitId))
            {
                continue; // Skip if visit is already used
            }

            var currentChain = new List<Visit> { startVisit };
            var attractionsInChain = new HashSet<Guid> { startVisit.AttractionVisited.AttractionId };

            for (var j = i + 1; j < userVisits.Count; j++)
            {
                var potentialPartner = userVisits[j];

                if (!IsInComboWindow(startVisit.EntryTime, potentialPartner.EntryTime))
                {
                    break;
                }

                if (attractionsInChain.Add(potentialPartner.AttractionVisited.AttractionId))
                {
                    currentChain.Add(potentialPartner);
                }
            }

            if (currentChain.Count >= 2)
            {
                totalPoints += (currentChain.Count - 1) * _bonusPoints;

                foreach (var visitInChain in currentChain)
                {
                    usedVisitsIds.Add(visitInChain.VisitId);
                }
            }
        }

        return totalPoints;
    }

    private bool IsInComboWindow(DateTimeOffset firstVisit, DateTimeOffset currentVisit)
    {
        return currentVisit - firstVisit <= _windowLength;
    }
}
