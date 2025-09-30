using DTOs.Request.Time;
using DTOs.Response.Time;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("time")]
[AllowAnonymous]
public class TimeController(ITimeService timeService) : ControllerBase
{
    private readonly ITimeService _timeService = timeService;

    [HttpGet]
    public ActionResult<DateTimeOffset> GetCurrentTime()
    {
        var currentTime = _timeService.CurrentTime;

        var dto = new GetTimeDTO()
        {
            TimeValue = currentTime.ToString("yyyy-MM-ddTHH:mm")
        };

        return Ok(dto);
    }

    [HttpPost]
    public IActionResult SetCustomTime([FromBody] SetTimeRequest request)
    {
        _timeService.SetCurrentTime(request.TimeValue);

        return NoContent();
    }
}
