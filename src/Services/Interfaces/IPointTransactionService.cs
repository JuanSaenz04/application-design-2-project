using DTOs.Response.PointTransaction;

namespace Services.Interfaces;

public interface IPointTransactionService
{
    GetPointTransactionsResponseDTO GetTransactionsForUser(Guid userId);
}
