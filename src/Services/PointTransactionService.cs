using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Reward;
using DTOs.Response.PointTransaction;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class PointTransactionService(IRepository<PointTransaction> transactionRepository, IRepository<Reward> rewardRepository, IRepository<Score> scoreRepository, ITimeService timeService, IMapper mapper) : IPointTransactionService
{
    public GetPointTransactionsResponseDTO GetTransactionsForUser(Guid userId)
    {
        var transactions = transactionRepository
            .GetAll(t => t.UserId == userId)
            .OrderByDescending(t => t.Timestamp)
            .Select(mapper.Map<PointTransactionDTO>)
            .ToList();

        return new GetPointTransactionsResponseDTO(transactions);
    }

    public Guid AddRewardTrade(Guid userId, RewardIdDTO dto)
    {
        var reward = rewardRepository.GetById(dto.RewardId) ?? throw new NotFoundException<Reward>(dto.RewardId);
        if (reward.Quantity == 0)
        {
            throw new NoRewardsLeftException();
        }

        var userPoints = GetUserPoints(userId);
        if (userPoints < reward.Cost)
        {
            throw new NotEnoughPoints();
        }

        var transaction = new PointTransaction
        {
            UserId = userId,
            Points = -reward.Cost,
            Reason = "Reward trade: " + reward.Name,
        };

        DecreaseRewardQuantity(reward);
        UpdatePointScore(userId, -reward.Cost);

        transactionRepository.Add(transaction);
        transactionRepository.Save();

        return transaction.PointTransactionId;
    }

    private int GetUserPoints(Guid userId)
    {
        return scoreRepository.GetAll(s => s.UserId == userId).Sum(t => t.AccumulatedPoints);
    }

    private void DecreaseRewardQuantity(Reward reward)
    {
        --reward.Quantity;
        rewardRepository.Save();
    }

    private void UpdatePointScore(Guid userId, int points)
    {
        var now = timeService.CurrentTime;
        var date = DateOnly.FromDateTime(now.LocalDateTime);
        scoreRepository.Add(new Score()
        {
            UserId = userId,
            LastUpdated = now,
            Date = date,
            AccumulatedPoints = points
        });
        scoreRepository.Save();
    }
}
