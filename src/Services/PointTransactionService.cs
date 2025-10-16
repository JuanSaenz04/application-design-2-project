using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Reward;
using DTOs.Response.PointTransaction;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class PointTransactionService(IRepository<PointTransaction> transactionRepository, IRepository<Reward> rewardRepository, IMapper mapper) : IPointTransactionService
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

    public Guid AddTransactionForUser(Guid userId, RewardIdDTO dto)
    {
        var reward = rewardRepository.GetById(dto.RewardId) ?? throw new NotFoundException<Reward>(dto.RewardId);
        if (reward.Quantity == 0)
        {
            throw new NoRewardsLeftException();
        }

        var transaction = new PointTransaction
        {
            UserId = userId,
            Points = -reward.Cost,
            Reason = "Reward transaction: " + reward.Name,
        };

        transactionRepository.Add(transaction);
        transactionRepository.Save();

        return transaction.PointTransactionId;
    }
}
