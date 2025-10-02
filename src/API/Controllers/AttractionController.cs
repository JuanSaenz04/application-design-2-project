using API.Filters;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using DTOs.Response.Incident;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("attractions")]
[Produces("application/json")]
public class AttractionController(IAttractionService attractionService) : ControllerBase
{
    private readonly IAttractionService _attractionService = attractionService;

    /// <summary>
    /// Obtiene un listado de todas las atracciones.
    /// </summary>
    /// <returns>El listado de atracciones.</returns>
    /// <response code="200">Listado de atracciones obtenido exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpGet]
    [RoleAuthorize(Roles = "Administrator,Operator,Visitor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<AttractionSummaryDto>> GetAttractions()
    {
        var attractions = _attractionService.GetAttractionSummaries();
        return Ok(attractions);
    }

    /// <summary>
    /// Crea una nueva atracción.
    /// </summary>
    /// <param name="creationDto">Datos de creación de la atracción.</param>
    /// <returns>El id de la atracción creada.</returns>
    /// <response code="201">Atracción creada exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="409">Ya existe una atracción con el mismo nombre.</response>
    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult AddAttraction([FromBody] AttractionCreationDto creationDto)
    {
        var attractionId = _attractionService.AddAttraction(creationDto);
        return CreatedAtAction(nameof(GetAttractionById), new { attractionId }, new { attractionId = attractionId });
    }

    /// <summary>
    /// Agrega un incidente a una atracción.
    /// </summary>
    /// <param name="attractionId">El id de la atracción.</param>
    /// <param name="dto">Los datos del incidente.</param>
    /// <returns>El id de la incidencia creada.</returns>
    /// <response code="201">Incidente creado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpPost("{attractionId}/incidents")]
    [RoleAuthorize(Roles = "Administrator,Operator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult AddIncidentToAttraction([FromRoute] Guid attractionId, [FromBody] IncidentDto dto)
    {
        var incidentId = _attractionService.AddIncidentToAttraction(attractionId, dto);
        return CreatedAtAction(nameof(GetIncidentsOfAttraction), new { attractionId }, new { incidentId = incidentId });
    }

    /// <summary>
    /// Obtiene los detalles de una atracción por su ID.
    /// </summary>
    /// <param name="attractionId">El id de la atracción.</param>
    /// <returns>Los detalles de la atracción.</returns>
    /// <response code="200">Detalles de la atracción obtenidos exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpGet("{attractionId}")]
    [RoleAuthorize(Roles = "Administrator,Operator,Visitor")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<AttractionDetailDto> GetAttractionById([FromRoute] Guid attractionId)
    {
        var attraction = _attractionService.GetAttractionById(attractionId);
        return Ok(attraction);
    }

    /// <summary>
    /// Obtiene los incidentes asociados a una atracción.
    /// </summary>
    /// <param name="attractionId">El id de la atracción.</param>
    /// <returns>Los incidentes de la atracción.</returns>
    /// <response code="200">Incidentes obtenidos exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpGet("{attractionId}/incidents")]
    [RoleAuthorize(Roles = "Administrator,Operator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<IncidentDto>> GetIncidentsOfAttraction([FromRoute] Guid attractionId)
    {
        var incidents = _attractionService.GetIncidentsOfAttraction(attractionId);
        return Ok(incidents);
    }

    /// <summary>
    /// Actualiza una atracción existente.
    /// </summary>
    /// <param name="attractionId">El id de la atracción a actualizar.</param>
    /// <param name="dto">Los nuevos datos de la atracción.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Atracción actualizada exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpPut("{attractionId}")]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateAttraction([FromRoute] Guid attractionId, [FromBody] AttractionCreationDto dto)
    {
        _attractionService.UpdateAttraction(attractionId, dto);
        return NoContent();
    }

    /// <summary>
    /// Elimina una atracción por su ID.
    /// </summary>
    /// <param name="attractionId">El id de la atracción a eliminar.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Atracción eliminada exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpDelete("{attractionId}")]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteAttraction([FromRoute] Guid attractionId)
    {
        _attractionService.DeleteAttraction(attractionId);
        return NoContent();
    }
}
