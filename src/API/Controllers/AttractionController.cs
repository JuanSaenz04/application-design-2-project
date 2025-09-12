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
        try
        {
            var attractions = _attractionService.GetAttractionSummaries();
            return Ok(attractions);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (System.Security.SecurityException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost]
    public IActionResult AddAttraction([FromBody] AttractionCreationDto creationDto)
    {
        try
        {
            _attractionService.AddAttraction(creationDto);
            return Created();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (System.Security.SecurityException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{attractionId}")]
    public ActionResult<AttractionDetailDto> GetAttractionById([FromRoute] Guid attractionId)
    {
        try
        {
            var attraction = _attractionService.GetAttractionById(attractionId);
            return Ok(attraction);
        }
        catch(UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch(System.Security.SecurityException)
        {
            return Forbid();
        }
        catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}
