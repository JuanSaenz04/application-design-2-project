using Domain;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerComboStrategy : IRankingStrategy
{
    private readonly TimeSpan _window;
    private readonly int _bonusPoints;

    public PointsPerComboStrategy()
    {
        _window = TimeSpan.FromMinutes(20);
        _bonusPoints = 5;
    }

    public IDictionary<Guid, int> ComputePoints(IEnumerable<Visit> visits)
    {
        var pointsPerUser = new Dictionary<Guid, int>();

        var usersvisits = visits.GroupBy(v => v.Visitor.UserId);

        foreach (var visitsByUser in usersvisits)
        {
            var userId = visitsByUser.Key;
            var visitsByUserOrdered = visitsByUser.OrderBy(v => v.EntryTime).ToList();
            var totalBonus = 0;
            var firstVisitTime = visitsByUserOrdered[0].EntryTime;
            var attractionsVisited = new Dictionary<Guid, int>();

            for (var visitIndex = 0; visitIndex < visitsByUserOrdered.Count; visitIndex++)
            {
                var currentVisit = visitsByUserOrdered[visitIndex];

                if (!IsInComboWindow(firstVisitTime, currentVisit.EntryTime ))
                {
                    if (Combo(attractionsVisited.Count))
                    {
                        totalBonus += (attractionsVisited.Count - 1) * _bonusPoints;
                    }

                    attractionsVisited.Clear();
                    firstVisitTime = currentVisit.EntryTime;
                }

                var visitEvaluatedAttractionId = currentVisit.AttractionVisited.AttractionId;
                attractionsVisited[visitEvaluatedAttractionId] = attractionsVisited.GetValueOrDefault(visitEvaluatedAttractionId) + 1;
            }

            if (Combo(attractionsVisited.Count))
            {
                totalBonus += (attractionsVisited.Count - 1) * _bonusPoints;
            }

            pointsPerUser[userId] = totalBonus;
        }

        return pointsPerUser;
    }

    private bool IsInComboWindow(DateTimeOffset firstVisit, DateTimeOffset currentVisit)
    {
        return currentVisit - firstVisit <= _window;
    }

    private bool Combo(int amountOfAttractions)
    {
        return amountOfAttractions >= 2;
    }
}
