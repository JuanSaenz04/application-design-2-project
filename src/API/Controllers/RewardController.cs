using API.Filters;
using DTOs.Request.Reward;
using DTOs.Response.Reward;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("rewards")]
public class RewardController(IRewardService rewardService) : ControllerBase
{
    [HttpGet]
    [RoleAuthorize]
    public ActionResult<IEnumerable<RewardSummaryDTO>> GetRewards()
    {
        var rewards = rewardService.GetRewards();
        return Ok(rewards);
    }

    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult<RewardCreatedResponseDTO> AddReward([FromBody] RewardCreationDTO dto)
    {
        var rewardId = rewardService.AddReward(dto);
        var responseDto = new RewardCreatedResponseDTO(rewardId);
        return CreatedAtAction(nameof(GetRewardById), new { rewardId }, responseDto);
    }

    [HttpGet("{rewardId}")]
    [RoleAuthorize]
    public ActionResult<RewardDetailDTO> GetRewardById([FromRoute] Guid rewardId)
    {
        var reward = rewardService.GetRewardById(rewardId);
        return Ok(reward);
    }
}
