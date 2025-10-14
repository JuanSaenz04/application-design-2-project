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

    private sealed class ComboResult
    {
        public int Points { get; set; }
        public int VisitCount { get; set; }
    }

    public List<PointTransaction> ComputePoints(IEnumerable<Visit> visits)
    {
        var transactions = new List<PointTransaction>();

        if (!visits.Any())
        {
            return [];
        }

        var usersId = visits.Select(v => v.Visitor.UserId).Distinct();

        foreach (var userId in usersId)
        {
            var usedVisitsIds = new HashSet<Guid>();
            var allVisits = visits
                .Where(v => v.Visitor.UserId == userId)
                .OrderBy(v => v.EntryTime)
                .ToList();

            var combo = CalculatePointsOfUserGreedy(allVisits, usedVisitsIds);
            if (combo.Points > 0)
            {
                transactions.Add(new PointTransaction
                {
                    UserId = userId,
                    Points = combo.Points,
                    Reason = $"Combo of {combo.VisitCount} different attractions within {_windowLength.TotalMinutes} minutes",
                    RankingStrategyName = Name,
                });
            }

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

        return transactions;
    }

    private ComboResult CalculatePointsOfUserGreedy(List<Visit> userVisits, HashSet<Guid> usedVisitsIds)
    {
        var totalPoints = 0;
        var totalVisits = 0;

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
                totalVisits += currentChain.Count;

                foreach (var visitInChain in currentChain)
                {
                    usedVisitsIds.Add(visitInChain.VisitId);
                }
            }
        }

        return new ComboResult { Points = totalPoints, VisitCount = totalVisits };
    }

    private bool IsInComboWindow(DateTimeOffset firstVisit, DateTimeOffset currentVisit)
    {
        return currentVisit - firstVisit <= _windowLength;
    }
}
