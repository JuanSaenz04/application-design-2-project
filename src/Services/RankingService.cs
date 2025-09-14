using DataAccess.Interfaces;
using Domain;
using DTOs.Response.User;
using Services.Interfaces;
using Services.RankingStrategies;

namespace Services;

public class RankingService(
    IRepository<Score> scoreRepository,
    IRepository<Visit> visitRepository,
    IRepository<User> userRepository,
    ITimeService timeService) : IRankingService
{
    // In the future the active strategy should be persisted in the database
    // to comply with REST statelessness.
    private static IRankingStrategy ActiveStrategy { get; set; } = new PointsPerAttractionStrategy();

    public IEnumerable<UserScoreDTO> GetTop10RankedVisitors()
    {
        UpdateUserRankings();

        var now = timeService.CurrentTime;
        var today = DateOnly.FromDateTime(now.LocalDateTime);

        var userScores = scoreRepository
            .GetAll(s => s.Date == today)
            .GroupBy(s => s.UserId)
            .Select(g => new { UserId = g.Key, TotalScore = g.Sum(s => s.AccumulatedPoints) })
            .OrderByDescending(u => u.TotalScore)
            .Take(10)
            .ToList();

        if (userScores.Count == 0)
        {
            return [];
        }

        var idSet = userScores.Select(u => u.UserId).ToHashSet();

        var users = userRepository
            .GetAll(u => idSet.Contains(u.UserId))
            .ToList();

        var scoreByUser = userScores.ToDictionary(u => u.UserId, u => u.TotalScore);

        var dtos = users
            .Select(u => new UserScoreDTO(u.UserId, u.Email, scoreByUser[u.UserId]))
            .OrderByDescending(dto => dto.TotalScore);

        return dtos;
    }

    private void UpdateUserRankings()
    {
        var now = timeService.CurrentTime;
        var date = DateOnly.FromDateTime(now.LocalDateTime);

        var lastScoreUpdate = GetLastScoreUpdateDate();

        var visitsInWindow = visitRepository
            .GetAll(v => v.EntryTime > lastScoreUpdate)
            .ToList();

        var newPointsPerUser = ActiveStrategy.ComputePoints(visitsInWindow);

        foreach (var (userId, newPoints) in newPointsPerUser)
        {
            var score = scoreRepository
                .GetAll(s => s.UserId == userId && s.Date == date)
                .FirstOrDefault();

            if (score is null)
            {
                score = new Score
                {
                    UserId = userId,
                    Date = date,
                    AccumulatedPoints = newPoints,
                    LastUpdated = now
                };
                scoreRepository.Add(score);
            }
            else
            {
                score.AccumulatedPoints += newPoints;
                score.LastUpdated = now;
            }
        }

        scoreRepository.Save();
    }

    private DateTimeOffset GetLastScoreUpdateDate()
    {
        var now = timeService.CurrentTime;
        var date = DateOnly.FromDateTime(now.LocalDateTime);

        var lastScore = scoreRepository
            .GetAll(s => s.Date == date)
            .OrderByDescending(s => s.LastUpdated)
            .FirstOrDefault();

        return lastScore?.LastUpdated
            ?? new DateTimeOffset(now.Date, now.Offset); // today 00:00
    }

    public void SetRankingStrategy(string strategyName)
    {
        // Update rankings with the current strategy before changing it
        UpdateUserRankings();

        var newStrategy = RankingStrategiesFactory.GetStrategy(strategyName);
        ActiveStrategy = newStrategy;
    }
}
