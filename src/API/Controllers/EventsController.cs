using DTOs.Request.Event;
using DTOs.Response.Event;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("events")]
[Authorize(Roles = "Administrator,Operator")]
public class EventsController(IEventService eventService) : ControllerBase
{
    private readonly IEventService _eventService = eventService;

    [HttpGet]
    [AllowAnonymous]
    public ActionResult<IEnumerable<EventSummaryDTO>> GetEvents()
    {
        var events = _eventService.GetEvents();
        return Ok(events);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public ActionResult<EventCreatedResponseDTO> AddEvent([FromBody] EventCreationDTO dto)
    {
        var eventId = _eventService.AddEvent(dto);
        var responseDto = new EventCreatedResponseDTO(eventId);
        return CreatedAtAction(nameof(GetEventById), new { eventId }, responseDto);
    }

    [HttpGet("{eventId}")]
    [AllowAnonymous]
    public ActionResult<EventDetailDTO> GetEventById([FromRoute] Guid eventId)
    {
        var @event = _eventService.GetEventById(eventId);
        return Ok(@event);
    }

    [HttpDelete("{eventId}")]
    [Authorize(Roles = "Administrator")]
    public ActionResult DeleteEvent([FromRoute] Guid eventId)
    {
        _eventService.DeleteEvent(eventId);
        return NoContent();
    }
}
