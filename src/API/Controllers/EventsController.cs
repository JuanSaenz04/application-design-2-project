using API.Filters;
using DTOs.Request.Attraction;
using DTOs.Request.Event;
using DTOs.Response.Attraction;
using DTOs.Response.Event;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("events")]
[Produces("application/json")]
public class EventsController(IEventService eventService) : ControllerBase
{
    private readonly IEventService _eventService = eventService;

    /// <summary>
    /// Obtiene un listado de todos los eventos.
    /// </summary>
    /// <returns>El listado de eventos.</returns>
    /// <response code="200">Listado de eventos obtenido exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpGet]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<EventSummaryDTO>> GetEvents()
    {
        var events = _eventService.GetEvents();
        return Ok(events);
    }

    /// <summary>
    /// Crea un nuevo evento.
    /// </summary>
    /// <param name="dto">Los datos del evento a crear.</param>
    /// <returns>El id del evento creado.</returns>
    /// <response code="201">Evento creado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<EventCreatedResponseDTO> AddEvent([FromBody] EventCreationDTO dto)
    {
        var eventId = _eventService.AddEvent(dto);
        var responseDto = new EventCreatedResponseDTO(eventId);
        return CreatedAtAction(nameof(GetEventById), new { eventId }, responseDto);
    }

    /// <summary>
    /// Obtiene los detalles de un evento por su ID.
    /// </summary>
    /// <param name="eventId">El id del evento.</param>
    /// <returns>El detalle del evento.</returns>
    /// <response code="200">Detalles del evento obtenidos exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">Evento no encontrado.</response>
    [HttpGet("{eventId}")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<EventDetailDTO> GetEventById([FromRoute] Guid eventId)
    {
        var @event = _eventService.GetEventById(eventId);
        return Ok(@event);
    }

    /// <summary>
    /// Elimina un evento por su ID.
    /// </summary>
    /// <param name="eventId">El id del evento a eliminar.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Evento eliminado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Evento no encontrado.</response>
    [HttpDelete("{eventId}")]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeleteEvent([FromRoute] Guid eventId)
    {
        _eventService.DeleteEvent(eventId);
        return NoContent();
    }

    /// <summary>
    /// Obtiene las atracciones incluidas en un evento.
    /// </summary>
    /// <param name="eventId">El id del evento.</param>
    /// <returns>Las atracciones del evento.</returns>
    /// <response code="200">Listado de atracciones obtenido exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">Evento no encontrado.</response>
    [HttpGet("{eventId}/attractions")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<AttractionSummaryEventDTO>> GetAttractions([FromRoute] Guid eventId)
    {
        var attractions = _eventService.GetAttractions(eventId);
        return Ok(attractions);
    }

    /// <summary>
    /// Añade una atracción a un evento.
    /// </summary>
    /// <param name="eventId">El id del evento.</param>
    /// <param name="dto">El id de la atracción a añadir.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Atracción añadida exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Evento o atracción no encontrado.</response>
    [HttpPost("{eventId}/attractions")]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult AddAttraction([FromRoute] Guid eventId, [FromBody] AttractionIdDTO dto)
    {
        _eventService.AddAttraction(eventId, dto);
        return NoContent();
    }

    /// <summary>
    /// Elimina una atracción de un evento.
    /// </summary>
    /// <param name="eventId">El id del evento.</param>
    /// <param name="attractionId">El id de la atracción a eliminar.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Atracción eliminada exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Evento no encontrado.</response>
    [HttpDelete("{eventId}/attractions/{attractionId}")]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult DeleteAttraction([FromRoute] Guid eventId, [FromRoute] Guid attractionId)
    {
        _eventService.DeleteAttraction(eventId, attractionId);
        return NoContent();
    }
}
