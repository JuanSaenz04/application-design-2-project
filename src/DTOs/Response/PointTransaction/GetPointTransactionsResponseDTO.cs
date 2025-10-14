namespace DTOs.Response.PointTransaction;

public record GetPointTransactionsResponseDTO(
    IEnumerable<PointTransactionDTO> Transactions);
