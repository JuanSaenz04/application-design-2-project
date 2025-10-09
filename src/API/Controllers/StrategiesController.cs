using API.Filters;
using DTOs.Request.Ranking;
using DTOs.Response.Ranking;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("strategies")]
[RoleAuthorize(Roles = "Administrator")]
public class StrategiesController(
    IRankingStrategyProvider strategyProvider,
    IRankingStrategyRegistry strategyRegistry,
    IRankingService rankingService) : ControllerBase
{
    [HttpPut("active")]
    public IActionResult SetRankingStrategy([FromBody] SetRankingStrategyDTO dto)
    {
        rankingService.SetRankingStrategy(dto.StrategyName);
        return NoContent();
    }

    [HttpGet]
    public ActionResult<AvailableStrategiesDTO> GetAvailableStrategies()
    {
        var activeStrategy = strategyProvider.GetActiveStrategy().Name;
        var availableStrategies = strategyRegistry.GetAllStrategyNames();

        return Ok(new AvailableStrategiesDTO(activeStrategy, availableStrategies));
    }
}
