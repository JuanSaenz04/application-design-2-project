using API.Filters;
using DTOs.Request.Ranking;
using DTOs.Response.Ranking;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("strategies")]
[RoleAuthorize(Roles = "Administrator")]
[Produces("application/json")]
public class StrategiesController(
    IRankingStrategyProvider strategyProvider,
    IRankingStrategyRegistry strategyRegistry,
    IRankingService rankingService) : ControllerBase
{
    /// <summary>
    /// Establece la estrategia de ranking activa.
    /// </summary>
    /// <param name="dto">La estrategia a establecer.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Estrategia establecida correctamente.</response>
    /// <response code="400">La estrategia proporcionada no es válida.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpPut("active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult SetRankingStrategy([FromBody] SetRankingStrategyDTO dto)
    {
        rankingService.SetRankingStrategy(dto.StrategyName);
        return NoContent();
    }

    /// <summary>
    /// Obtiene la estrategia de ranking activa y las estrategias disponibles.
    /// </summary>
    /// <returns>La estrategia de ranking activa y las estrategias disponibles.</returns>
    /// <response code="200">Estrategia obtenida correctamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<AvailableStrategiesDTO> GetAvailableStrategies()
    {
        var activeStrategy = strategyProvider.GetActiveStrategy().Name;
        var availableStrategies = strategyRegistry.GetAllStrategyNames();

        return Ok(new AvailableStrategiesDTO(activeStrategy, availableStrategies));
    }
}
