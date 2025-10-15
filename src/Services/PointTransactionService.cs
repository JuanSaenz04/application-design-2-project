using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Response.PointTransaction;
using Services.Interfaces;

namespace Services;

public class PointTransactionService(
    IRepository<PointTransaction> transactionRepository,
    IMapper mapper) : IPointTransactionService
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
}
