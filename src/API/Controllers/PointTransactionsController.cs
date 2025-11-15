using API.Filters;
using DTOs.Request.Reward;
using DTOs.Response.PointTransaction;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("point-transactions")]
[RoleAuthorize]
[Produces("application/json")]
public class PointTransactionController(
    IPointTransactionService pointTransactionService,
    ICurrentUserService currentUserService) : ControllerBase
{
    /// <summary>
    /// Obtiene las transacciones de puntos del usuario autenticado.
    /// </summary>
    /// <returns>La lista de transacciones del usuario autenticado.</returns>
    /// <response code="200">Lista de transacciones obtenida exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<GetPointTransactionsResponseDTO> GetPointTransactions()
    {
        var currentUserId = currentUserService.GetCurrentUserId();
        var dto = pointTransactionService.GetTransactionsForUser(currentUserId);

        return Ok(dto);
    }

    /// <summary>
    /// Registra el canje de una recompensa por parte del usuario autenticado.
    /// </summary>
    /// <param name="dto">Los datos de la recompensa a canjear.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Canje registrado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">Recompensa no encontrada.</response>
    /// <response code="409">El usuario no posee puntos suficientes para canjear la recompensa.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult AddRewardTrade([FromBody] RewardIdDTO dto)
    {
        var currentUserId = currentUserService.GetCurrentUserId();
        pointTransactionService.AddRewardTrade(currentUserId, dto);
        return NoContent();
    }
}
