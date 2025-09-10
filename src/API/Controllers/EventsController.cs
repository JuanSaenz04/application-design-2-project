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
        var events = _eventService.GetEventSummariesList();
        return Ok(events);
    }

    [HttpPost]
    public ActionResult AddEvent([FromBody] EventCreationDTO dto)
    {
        _eventService.RegisterEvent(dto);
        return Created();
    }

    [HttpGet("{eventId}")]
    public ActionResult<EventDetailDTO> GetEventById([FromRoute] Guid eventId)
    {
        var @event = _eventService.GetEventSummaryById(eventId);
        return Ok(@event);
    }
}
