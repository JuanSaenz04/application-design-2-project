using API.Filters;
using DTOs.Response.Incident;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("incidents")]
[RoleAuthorize(Roles = "Administrator,Operator")]
[Produces("application/json")]
public class IncidentController(IIncidentService incidentService) : ControllerBase
{
    private readonly IIncidentService _incidentService = incidentService;

    /// <summary>
    /// Obtiene un listado de todos los incidentes.
    /// </summary>
    /// <returns>El listado de incidentes.</returns>
    /// <response code="200">Listado de incidentes obtenido exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IEnumerable<IncidentDto>> GetIncidents()
    {
        var incidents = _incidentService.GetIncidents();
        return Ok(incidents);
    }

    /// <summary>
    /// Obtiene los detalles de un incidente por su ID.
    /// </summary>
    /// <param name="incidentId">El id del incidente.</param>
    /// <returns>Los detalles del incidente.</returns>
    /// <response code="200">Detalles del incidente obtenidos exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Incidente no encontrado.</response>
    [HttpGet("{incidentId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IncidentDto> GetIncidentById([FromRoute] Guid incidentId)
    {
        var incident = _incidentService.GetIncidentById(incidentId);
        return Ok(incident);
    }

    /// <summary>
    /// Actualiza un incidente existente.
    /// </summary>
    /// <param name="incidentId">El id del incidente a actualizar.</param>
    /// <param name="dto">Los nuevos datos del incidente.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Incidente actualizado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Incidente no encontrado.</response>
    [HttpPut("{incidentId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateIncident([FromRoute] Guid incidentId, [FromBody] IncidentDto dto)
    {
        _incidentService.UpdateIncident(incidentId, dto);
        return NoContent();
    }

    /// <summary>
    /// Elimina un incidente por su ID.
    /// </summary>
    /// <param name="incidentId">El id del incidente a eliminar.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Incidente eliminado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Incidente no encontrado.</response>
    [HttpDelete("{incidentId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteIncident([FromRoute] Guid incidentId)
    {
        _incidentService.DeleteIncident(incidentId);
        return NoContent();
    }
}
