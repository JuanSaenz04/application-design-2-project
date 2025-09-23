using DTOs.Request.Ranking;
using DTOs.Response.Ranking;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("api/ranking")]
public class RankingController(IRankingService rankingService) : ControllerBase
{
    [HttpGet]
    public ActionResult<ScoreBoardDTO> GetTop10RankedVisitors()
    {
        var topVisitors = rankingService.GetTop10RankedVisitors();
        return Ok(new ScoreBoardDTO(topVisitors));
    }

    [HttpPost("strategy")]
    public IActionResult SetRankingStrategy([FromBody] SetRankingStrategyDTO dto)
    {
        rankingService.SetRankingStrategy(dto.StrategyName);
        return NoContent();
    }
}
