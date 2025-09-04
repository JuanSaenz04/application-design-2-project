using DTOs.Time;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("time")]
public class TimeController(ITimeService timeService) : ControllerBase
{
    private readonly ITimeService _timeService = timeService;

    [HttpGet]
    public ActionResult<DateTimeOffset> GetCurrentTime()
    {
        var currentTime = _timeService.CurrentTime;

        var formattedTime = currentTime.ToString("yyyy-MM-ddTHH:mm");

        return Ok(formattedTime);
    }

    [HttpPost]
    public IActionResult SetCustomTime([FromBody] SetTimeRequest request)
    {
        _timeService.SetCurrentTime(request.TimeValue);

        return NoContent();
    }
}
