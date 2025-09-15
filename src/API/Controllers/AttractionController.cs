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
    public ActionResult<IEnumerable<AttractionSummaryDto>> GetAttractions()
    {
        var attractions = _attractionService.GetAttractionSummaries();
        return Ok(attractions);
    }

    [HttpPost]
    public IActionResult AddAttraction([FromBody] AttractionCreationDto creationDto)
    {
        _attractionService.AddAttraction(creationDto);
        return Created();
    }

    [HttpGet("{attractionId}")]
    public ActionResult<AttractionDetailDto> GetAttractionById([FromRoute] Guid attractionId)
    {
        var attraction = _attractionService.GetAttractionById(attractionId);
        return Ok(attraction);
    }

    [HttpGet("{attractionId}/incidents")]
    public ActionResult<IEnumerable<IncidentDto>> GetIncidentsOfAttraction([FromRoute] Guid attractionId)
    {
        var incidents = _attractionService.GetIncidentsOfAttraction(attractionId);
        return Ok(incidents);
    }

    [HttpPut("{attractionId}")]
    public IActionResult UpdateAttraction([FromRoute] Guid attractionId, [FromBody] AttractionCreationDto dto)
    {
        _attractionService.UpdateAttraction(attractionId, dto);
        return NoContent();
    }

    [HttpDelete("{attractionId}")]
    public IActionResult DeleteAttraction([FromRoute] Guid attractionId)
    {
        _attractionService.DeleteAttraction(attractionId);
        return NoContent();
    }

    [HttpPost("{attractionId}/incidents")]
    public IActionResult AddIncidentToAttraction([FromRoute] Guid attractionId, [FromBody] IncidentDto dto)
    {
        _attractionService.AddIncidentToAttraction(attractionId, dto);
        return Created();
    }
}
