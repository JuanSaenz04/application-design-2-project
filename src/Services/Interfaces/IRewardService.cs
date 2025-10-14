using DTOs.Response.Reward;

namespace Services.Interfaces;

public interface IRewardService
{
    public IEnumerable<RewardSummaryDTO> GetRewards();
}
