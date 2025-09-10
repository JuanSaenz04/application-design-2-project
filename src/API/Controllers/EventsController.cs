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
        var admins = _eventService.GetEventSummariesList();
        return Ok(admins);
    }

    [HttpPost]
    public ActionResult AddEvent([FromBody] EventCreationDTO dto)
    {
        _eventService.RegisterEvent(dto);
        return Created();
    }
}
