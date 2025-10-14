namespace DTOs.Response.Reward;

public class RewardSummaryDTO
{
    public Guid RewardId { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
}
