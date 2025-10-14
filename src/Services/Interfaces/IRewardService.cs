using DTOs.Request.Reward;
using DTOs.Response.Reward;

namespace Services.Interfaces;

public interface IRewardService
{
    public IEnumerable<RewardSummaryDTO> GetRewards();
    public Guid AddReward(RewardCreationDTO dto);
    public RewardDetailDTO GetRewardById(Guid rewardId);
}
