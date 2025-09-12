using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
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
}
