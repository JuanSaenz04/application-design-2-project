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
        var result = new Dictionary<Guid, int>();

        var usersvisits = visits.GroupBy(v => v.Visitor.UserId);

        foreach (var visitsByUser in usersvisits)
        {
            var userId = visitsByUser.Key;

            var visitsByUserOrdered = visitsByUser.OrderBy(v => v.EntryTime).ToList();

            var totalBonus = 0;

            var firstVisitTime = visitsByUserOrdered[0].EntryTime;

            var counts = new Dictionary<Guid, int>();

            for (var visitEvaluatedIndex = 0; visitEvaluatedIndex < visitsByUserOrdered.Count; visitEvaluatedIndex++)
            {
                if (visitsByUserOrdered[visitEvaluatedIndex].EntryTime - firstVisitTime > _window)
                {
                    if (counts.Count >= 2)
                    {
                        totalBonus += (counts.Count - 1) * _bonusPoints;
                    }

                    counts.Clear();
                    firstVisitTime = visitsByUserOrdered[visitEvaluatedIndex].EntryTime;
                }

                var visitEvaluatedAttractionId = visitsByUserOrdered[visitEvaluatedIndex].AttractionVisited.AttractionId;
                counts[visitEvaluatedAttractionId] = counts.GetValueOrDefault(visitEvaluatedAttractionId) + 1;
            }

            if (counts.Count >= 2)
            {
                totalBonus += (counts.Count - 1) * _bonusPoints;
            }

            result[userId] = totalBonus;
        }

        return result;
    }
}
