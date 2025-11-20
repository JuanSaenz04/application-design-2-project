using DataAccess.Interfaces;
using Domain;
using DTOs.Response.User;
using Services.Interfaces;

namespace Services;

public class RankingService(
    IRepository<Score> scoreRepository,
    IRepository<Visit> visitRepository,
    IRepository<User> userRepository,
    IRepository<PointTransaction> transactionRepository,
    ITimeService timeService,
    IRankingStrategyProvider strategyProvider) : IRankingService
{
    private IRankingStrategy ActiveStrategy => strategyProvider.GetActiveStrategy();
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

        var visitsInWindow = visitRepository
            .GetAll(v => !v.AccountedForPoints && DateOnly.FromDateTime(v.EntryTime.LocalDateTime) == date)
            .ToList();

        var transactions = ActiveStrategy.ComputePoints(visitsInWindow);

        transactions.ForEach(t => t.Timestamp = now);
        transactions.ForEach(transactionRepository.Add);

        var newPointsPerUser = transactions
            .GroupBy(t => t.UserId)
            .Select(g => (UserId: g.Key, NewPoints: g.Sum(t => t.Points)))
            .ToList();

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

    public void SetRankingStrategy(string strategyName)
    {
        UpdateUserRankings();

        var now = timeService.CurrentTime;

        var previousVisits = visitRepository
            .GetAll(v => !v.AccountedForPoints
                && DateOnly.FromDateTime(now.LocalDateTime) == DateOnly.FromDateTime(v.EntryTime.LocalDateTime))
            .ToList();

        foreach (var visit in previousVisits)
        {
            visit.AccountedForPoints = true;
        }

        strategyProvider.SetActiveStrategy(strategyName);
    }
}
