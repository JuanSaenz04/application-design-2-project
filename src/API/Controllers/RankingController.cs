using API.Filters;
using DTOs.Response.Ranking;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("ranking")]
[RoleAuthorize(Roles = "Administrator")]
[Produces("application/json")]
public class RankingController(IRankingService rankingService) : ControllerBase
{
    /// <summary>
    /// Obtiene el top 10 de visitantes mejor rankeados.
    /// </summary>
    /// <returns>El top 10 de visitantes mejor rankeados.</returns>
    /// <response code="200">Top 10 de visitantes obtenido exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<ScoreBoardDTO> GetTop10RankedVisitors()
    {
        var topVisitors = rankingService.GetTop10RankedVisitors();
        return Ok(new ScoreBoardDTO(topVisitors));
    }
}
