using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("access")]
[Authorize(Roles = "Administrator,Operator")]
public class AccessController(IAccessService accessService) : ControllerBase
{
    private readonly IAccessService _accessService = accessService;

    [HttpPost]
    public ActionResult Create([FromBody] VisitCreationDto dto)
    {
        _accessService.EnterAttraction(dto.AttractionId, dto.TicketId);
        return CreatedAtAction(nameof(Create), new { id = dto.TicketId }, dto);
    }

    [HttpPut("{ticketId}")]
    public ActionResult Exit([FromRoute] Guid ticketId)
    {
        _accessService.ExitAttraction(ticketId);
        return NoContent();
    }

    [HttpGet("{attractionId}/visits")]
    public ActionResult GetVisitsBetweenDates([FromRoute] Guid attractionId, [FromQuery] DateTimeOffset startDate, [FromQuery] DateTimeOffset endDate)
    {
        var visitsCount = _accessService.GetVisitsBetweenDates(attractionId, startDate, endDate);
        return Ok(visitsCount);
    }
}
