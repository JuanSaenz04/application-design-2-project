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

    [HttpPut("{visitId}")]
    public ActionResult Exit([FromRoute] Guid visitId)
    {
        _accessService.ExitAttraction(visitId);
        return NoContent();
    }

    [HttpGet("visits")]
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
