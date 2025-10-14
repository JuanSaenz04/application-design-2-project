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
    public ActionResult<IEnumerable<RewardSummaryDTO>> GetRewards()
    {
        var rewards = rewardService.GetRewards();
        return Ok(rewards);
    }

    [HttpPost]
    public ActionResult AddReward([FromBody] RewardCreationDTO dto)
    {
        var rewardId = rewardService.AddReward(dto);
        return Ok();
    }

    [HttpGet("{rewardId}")]
    public ActionResult<RewardDetailDTO> GetRewardById([FromRoute] Guid rewardId)
    {
        var reward = rewardService.GetRewardById(rewardId);
        return Ok(reward);
    }
}
