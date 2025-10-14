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
        var events = rewardService.GetRewards();
        return Ok(events);
    }
}
