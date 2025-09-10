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
}
