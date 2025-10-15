using DTOs.Request.Reward;
using DTOs.Response.PointTransaction;

namespace Services.Interfaces;

public interface IPointTransactionService
{
    GetPointTransactionsResponseDTO GetTransactionsForUser(Guid userId);
    public Guid AddTransactionForUser(Guid userId, RewardIdDTO dto);
}
