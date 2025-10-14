using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Reward;
using DTOs.Response.Reward;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class RewardService(IRepository<Reward> rewardRepository, IMapper mapper) : IRewardService
{
    public IEnumerable<RewardSummaryDTO> GetRewards()
    {
        return mapper.Map<IEnumerable<RewardSummaryDTO>>(rewardRepository.GetAll());
    }

    public Guid AddReward(RewardCreationDTO dto)
    {
        var reward = mapper.Map<Reward>(dto);
        rewardRepository.Add(reward);
        rewardRepository.Save();
        return reward.RewardId;
    }

    public RewardDetailDTO GetRewardById(Guid rewardId)
    {
        var reward = rewardRepository.GetById(rewardId) ?? throw new NotFoundException<Reward>(rewardId);
        return mapper.Map<RewardDetailDTO>(reward);
    }
}
