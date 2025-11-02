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
public class EventsController(IEventService eventService) : ControllerBase
{
    private readonly IEventService _eventService = eventService;

    [HttpGet]
    [RoleAuthorize]
    public ActionResult<IEnumerable<EventSummaryDTO>> GetEvents()
    {
        var events = _eventService.GetEvents();
        return Ok(events);
    }

    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult<EventCreatedResponseDTO> AddEvent([FromBody] EventCreationDTO dto)
    {
        var eventId = _eventService.AddEvent(dto);
        var responseDto = new EventCreatedResponseDTO(eventId);
        return CreatedAtAction(nameof(GetEventById), new { eventId }, responseDto);
    }

    [HttpGet("{eventId}")]
    [RoleAuthorize]
    public ActionResult<EventDetailDTO> GetEventById([FromRoute] Guid eventId)
    {
        var @event = _eventService.GetEventById(eventId);
        return Ok(@event);
    }

    [HttpDelete("{eventId}")]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult DeleteEvent([FromRoute] Guid eventId)
    {
        _eventService.DeleteEvent(eventId);
        return NoContent();
    }

    [HttpGet("{eventId}/attractions")]
    [RoleAuthorize]
    public ActionResult<IEnumerable<AttractionSummaryEventDTO>> GetAttractions([FromRoute] Guid eventId)
    {
        var attractions = _eventService.GetAttractions(eventId);
        return Ok(attractions);
    }

    [HttpPost("{eventId}/attractions")]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult AddAttraction([FromRoute] Guid eventId, [FromBody] AttractionIdDTO dto)
    {
        _eventService.AddAttraction(eventId, dto);
        return NoContent();
    }

    [HttpDelete("{eventId}/attractions/{attractionId}")]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult DeleteAttraction([FromRoute] Guid eventId, [FromRoute] Guid attractionId)
    {
        _eventService.DeleteAttraction(eventId, attractionId);
        return NoContent();
    }
}
