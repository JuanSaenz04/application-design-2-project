using API.Filters;
using DTOs.Response.Visit;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("access")]
[RoleAuthorize(Roles = "Administrator,Operator")]
[Produces("application/json")]
public class AccessController(IAccessService accessService) : ControllerBase
{
    private readonly IAccessService _accessService = accessService;

    /// <summary>
    /// Registra la entrada de un visitante a una atracción.
    /// </summary>
    /// <param name="dto">El payload de la solicitud.</param>
    /// <returns>El ID de la visita creada.</returns>
    /// <response code="201">Visita creada exitosamente.</response>
    /// <response code="404">Atracción o ticket no encontrado.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos
    /// necesarios o no se permite la entrada a la atracción.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult Create([FromBody] VisitCreationDto dto)
    {
        var visitId = _accessService.EnterAttraction(dto.AttractionId, dto.TicketId);
        return CreatedAtAction(nameof(Create), new { id = visitId }, new { visitId = visitId });
    }

    /// <summary>
    /// Registra la salida de un visitante de una atracción.
    /// </summary>
    /// <param name="visitId">El ID de la visita.</param>
    /// <returns>Nada.</returns>
    /// <response code="204">Salida registrada exitosamente.</response>
    /// <response code="404">Visita no encontrada.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpPut("{visitId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult Exit([FromRoute] Guid visitId)
    {
        _accessService.ExitAttraction(visitId);
        return NoContent();
    }

    /// <summary>
    /// Obtiene la cantidad de visitas a las atracciones entre dos fechas.
    /// </summary>
    /// <param name="startDate">La fecha de inicio de la consulta.</param>
    /// <param name="endDate">La fecha de fin de la consulta.</param>
    /// <returns>La cantidad de visitas a la atracción.</returns>
    /// <response code="200">Consulta realizada exitosamente.</response>
    /// <response code="404">Atracción no encontrada.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpGet("visits")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult GetAllAttractionsVisitsBetweenDates([FromQuery] DateTimeOffset startDate, [FromQuery] DateTimeOffset endDate)
    {
        var visits = _accessService.GetAllAttractionsVisitsBetweenDates(startDate, endDate);
        return Ok(visits);
    }

    [HttpGet("visits/unexited")]
    public ActionResult<GetVisitsDTO> GetAllUnexitedVisits()
    {
        var visits = _accessService.GetAllUnexitedVisits();
        return Ok(new GetVisitsDTO(visits));
    }
}
