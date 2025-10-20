using Domain;
using DTOs.Request.Reward;
using DTOs.Response.Reward;

namespace Services.Mapping;

public class RewardProfile : AutoMapper.Profile
{
    public RewardProfile()
    {
        CreateMap<Reward, RewardSummaryDTO>();
        CreateMap<Reward, RewardDetailDTO>();
        CreateMap<RewardCreationDTO, Reward>();
        CreateMap<RewardIdDTO, Reward>();
    }
}
