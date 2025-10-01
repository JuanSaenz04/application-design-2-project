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
        var visitId = _accessService.EnterAttraction(dto.AttractionId, dto.TicketId);
        return CreatedAtAction(nameof(Create), new { id = visitId }, new { visitId = visitId });
    }

    [HttpPut("{visitId}")]
    public ActionResult Exit([FromRoute] Guid visitId)
    {
        _accessService.ExitAttraction(visitId);
        return NoContent();
    }

    [HttpGet("{attractionId}/visits")]
    public ActionResult GetVisitsBetweenDates([FromRoute] Guid attractionId, [FromQuery] DateTimeOffset startDate, [FromQuery] DateTimeOffset endDate)
    {
        var visitsCount = _accessService.GetVisitsBetweenDates(attractionId, startDate, endDate);
        return Ok(visitsCount);
    }

    [HttpGet("/visits")]
    public ActionResult GetAllAttractionsVisitsBetweenDates([FromQuery] DateTimeOffset startDate, [FromQuery] DateTimeOffset endDate)
    {
        var visits = _accessService.GetAllAttractionsVisitsBetweenDates(startDate, endDate);
        return Ok(visits);
    }
}
