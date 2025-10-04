using API.Filters;
using DTOs.Request.Ranking;
using DTOs.Response.Ranking;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("ranking")]
[RoleAuthorize(Roles = "Administrator")]
public class RankingController(
    IRankingService rankingService,
    IRankingStrategyProvider strategyProvider,
    IRankingStrategyRegistry strategyRegistry) : ControllerBase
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

    [HttpGet("strategies")]
    public ActionResult<AvailableStrategiesDTO> GetAvailableStrategies()
    {
        var activeStrategy = strategyProvider.GetActiveStrategy().Name;
        var availableStrategies = strategyRegistry.GetAllStrategyNames();

        return Ok(new AvailableStrategiesDTO(activeStrategy, availableStrategies));
    }
}
