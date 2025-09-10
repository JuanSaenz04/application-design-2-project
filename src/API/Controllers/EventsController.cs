using DTOs.Request.Event;
using DTOs.Response.Event;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<EventSummaryDTO>> GetEvents()
    {
        var events = _eventService.GetEvents();
        return Ok(events);
    }

    [HttpPost]
    public ActionResult AddEvent([FromBody] EventCreationDTO dto)
    {
        _eventService.AddEvent(dto);
        return Created();
    }

    [HttpGet("{eventId}")]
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
}
