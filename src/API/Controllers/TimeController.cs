using DTOs.Request.Time;
using DTOs.Response.Time;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("time")]
[AllowAnonymous]
[Produces("application/json")]
public class TimeController(ITimeService timeService) : ControllerBase
{
    /// <summary>
    /// Obtiene la hora actual del sistema.
    /// </summary>
    /// <returns>La hora actual.</returns>
    /// <response code="200">Hora obtenida exitosamente.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<DateTimeOffset> GetCurrentTime()
    {
        var currentTime = timeService.CurrentTime;

        var dto = new GetTimeDTO()
        {
            TimeValue = currentTime.ToString("yyyy-MM-ddTHH:mm")
        };

        return Ok(dto);
    }

    /// <summary>
    /// Establece una hora personalizada en el sistema (solo para testing).
    /// </summary>
    /// <param name="request">La hora a establecer.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Hora establecida exitosamente.</response>
    /// <response code="400">Valor o formato de hora inválido.</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult SetCustomTime([FromBody] SetTimeRequest request)
    {
        timeService.SetCurrentTime(request.TimeValue);

        return NoContent();
    }
}
