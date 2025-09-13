namespace Domain;

public class Score
{
    public Guid ScoreId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset LastUpdated { get; set; }
    public int AccumulatedPoints { get; set; }
}