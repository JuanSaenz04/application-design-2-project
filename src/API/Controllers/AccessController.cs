using API.Filters;
using DTOs.Response.Visit;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("access")]
[RoleAuthorize(Roles = "Administrator,Operator")]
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

    [HttpGet("visits")]
    public ActionResult GetAllAttractionsVisitsBetweenDates([FromQuery] DateTimeOffset startDate, [FromQuery] DateTimeOffset endDate)
    {
        var visits = _accessService.GetAllAttractionsVisitsBetweenDates(startDate, endDate);
        return Ok(visits);
    }

    [HttpGet("visits/unexited")]
    public ActionResult<GetVisitsDTO> GetAllUnexitedVisits()
    {
        var visits = _accessService.GetAllUnexitedVisits();
        return Ok(new GetVisitsDTO(visits));
    }
}
