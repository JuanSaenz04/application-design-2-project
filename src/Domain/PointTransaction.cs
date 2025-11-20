namespace Domain;

public class PointTransaction
{
    public Guid PointTransactionId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
    public int Points { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string RankingStrategyName { get; set; } = string.Empty;
}
