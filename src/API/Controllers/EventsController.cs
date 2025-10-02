using DTOs.Request.Event;
using DTOs.Response.Event;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("events")]
[Authorize(Roles = "Administrator")]
public class EventsController(IEventService eventService) : ControllerBase
{
    private readonly IEventService _eventService = eventService;

    [HttpGet]
    [Authorize]
    public ActionResult<IEnumerable<EventSummaryDTO>> GetEvents()
    {
        var events = _eventService.GetEvents();
        return Ok(events);
    }

    [HttpPost]
    public ActionResult<EventCreatedResponseDTO> AddEvent([FromBody] EventCreationDTO dto)
    {
        var eventId = _eventService.AddEvent(dto);
        var responseDto = new EventCreatedResponseDTO(eventId);
        return CreatedAtAction(nameof(GetEventById), new { eventId }, responseDto);
    }

    [HttpGet("{eventId}")]
    [Authorize]
    public ActionResult<EventDetailDTO> GetEventById([FromRoute] Guid eventId)
    {
        var @event = _eventService.GetEventById(eventId);
        return Ok(@event);
    }

    [HttpDelete("{eventId}")]
    public ActionResult DeleteEvent([FromRoute] Guid eventId)
    {
        _eventService.DeleteEvent(eventId);
        return NoContent();
    }

    [HttpGet("{eventId}/attractions")]
    [Authorize]
    public ActionResult<IEnumerable<EventSummaryDTO>> GetAttractions([FromRoute] Guid eventId)
    {
        var attractions = _eventService.GetAttractions(eventId);
        return Ok(attractions);
    }

    [HttpPost("{eventId}/attractions")]
    public ActionResult AddAttraction([FromRoute] Guid eventId, [FromBody] Guid attractionId)
    {
        _eventService.AddAttraction(eventId, attractionId);
        return NoContent();
    }

    [HttpDelete("{eventId}/attractions/{attractionId}")]
    public ActionResult DeleteAttraction([FromRoute] Guid eventId, [FromRoute] Guid attractionId)
    {
        _eventService.DeleteAttraction(eventId, attractionId);
        return NoContent();
    }
}
