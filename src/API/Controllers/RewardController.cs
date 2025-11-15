using API.Filters;
using DTOs.Request.Reward;
using DTOs.Response.Reward;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("rewards")]
[Produces("application/json")]
public class RewardController(IRewardService rewardService) : ControllerBase
{
    /// <summary>
    /// Obtiene todas las recompensas disponibles.
    /// </summary>
    /// <returns>La lista de recompensas disponibles.</returns>
    /// <response code="200">Lista de recompensas obtenida exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpGet]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<RewardSummaryDTO>> GetRewards()
    {
        var rewards = rewardService.GetRewards();
        return Ok(rewards);
    }

    /// <summary>
    /// Agrega una nueva recompensa al sistema.
    /// </summary>
    /// <param name="dto">Los datos de la recompensa a agregar.</param>
    /// <returns>El ID de la recompensa creada.</returns>
    /// <response code="201">Recompensa creada exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<RewardCreatedResponseDTO> AddReward([FromBody] RewardCreationDTO dto)
    {
        var rewardId = rewardService.AddReward(dto);
        var responseDto = new RewardCreatedResponseDTO(rewardId);
        return CreatedAtAction(nameof(GetRewardById), new { rewardId }, responseDto);
    }

    /// <summary>
    /// Obtiene el detalle de una recompensa por su ID.
    /// </summary>
    /// <param name="rewardId">El ID de la recompensa a crear.</param>
    /// <returns>El detalle de la recompensa.</returns>
    /// <response code="200">Recompensa obtenida exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">Recompensa no encontrada.</response>
    [HttpGet("{rewardId}")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<RewardDetailDTO> GetRewardById([FromRoute] Guid rewardId)
    {
        var reward = rewardService.GetRewardById(rewardId);
        return Ok(reward);
    }
}
