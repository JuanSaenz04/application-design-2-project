namespace DTOs.Response.PointTransaction;

public record PointTransactionDTO(
    Guid PointTransactionId,
    Guid UserId,
    int Points,
    DateTimeOffset Timestamp,
    string Reason,
    string RankingStrategyName);
