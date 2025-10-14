using Domain;
using DTOs.Request.Reward;
using DTOs.Response.Reward;

namespace Services.Mapping;

public class RewardProfile : AutoMapper.Profile
{
    public RewardProfile()
    {
        CreateMap<Reward, RewardSummaryDTO>();
        CreateMap<RewardCreationDTO, Reward>();
    }
}
