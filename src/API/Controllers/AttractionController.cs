using API.Filters;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using DTOs.Response.Incident;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("attractions")]
public class AttractionController(IAttractionService attractionService) : ControllerBase
{
    private readonly IAttractionService _attractionService = attractionService;

    [HttpGet]
    [RoleAuthorize(Roles = "Administrator,Operator,Visitor")]
    public ActionResult<IEnumerable<AttractionSummaryDto>> GetAttractions()
    {
        var attractions = _attractionService.GetAttractionSummaries();
        return Ok(attractions);
    }

    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult AddAttraction([FromBody] AttractionCreationDto creationDto)
    {
        var attractionId = _attractionService.AddAttraction(creationDto);
        return CreatedAtAction(nameof(GetAttractionById), new { attractionId }, new { attractionId = attractionId });
    }

    [HttpPost("{attractionId}/incidents")]
    [RoleAuthorize(Roles = "Administrator,Operator")]
    public ActionResult AddIncidentToAttraction([FromRoute] Guid attractionId, [FromBody] IncidentDto dto)
    {
        var incidentId = _attractionService.AddIncidentToAttraction(attractionId, dto);
        return CreatedAtAction(nameof(GetIncidentsOfAttraction), new { attractionId }, new { incidentId = incidentId });
    }

    [HttpGet("{attractionId}")]
    [RoleAuthorize(Roles = "Administrator,Operator,Visitor")]
    public ActionResult<AttractionDetailDto> GetAttractionById([FromRoute] Guid attractionId)
    {
        var attraction = _attractionService.GetAttractionById(attractionId);
        return Ok(attraction);
    }

    [HttpGet("{attractionId}/incidents")]
    [RoleAuthorize(Roles = "Administrator,Operator")]
    public ActionResult<IEnumerable<IncidentDto>> GetIncidentsOfAttraction([FromRoute] Guid attractionId)
    {
        var incidents = _attractionService.GetIncidentsOfAttraction(attractionId);
        return Ok(incidents);
    }

    [HttpPut("{attractionId}")]
    [RoleAuthorize(Roles = "Administrator")]
    public IActionResult UpdateAttraction([FromRoute] Guid attractionId, [FromBody] AttractionCreationDto dto)
    {
        _attractionService.UpdateAttraction(attractionId, dto);
        return NoContent();
    }

    [HttpDelete("{attractionId}")]
    [RoleAuthorize(Roles = "Administrator")]
    public IActionResult DeleteAttraction([FromRoute] Guid attractionId)
    {
        _attractionService.DeleteAttraction(attractionId);
        return NoContent();
    }
}
