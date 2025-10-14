using DTOs.Response.Reward;
using Services.Interfaces;

namespace Services;

public class RewardService() : IRewardService
{
    public IEnumerable<RewardSummaryDTO> GetRewards()
    {
        return new List<RewardSummaryDTO>();
    }
}
