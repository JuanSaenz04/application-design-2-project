using DTOs.Response.Incident;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("incidents")]
[Authorize(Roles = "Administrator,Operator")]
public class IncidentController(IIncidentService incidentService) : ControllerBase
{
    private readonly IIncidentService _incidentService = incidentService;

    [HttpGet]
    public ActionResult<IEnumerable<IncidentDto>> GetIncidents()
    {
        var incidents = _incidentService.GetIncidents();
        return Ok(incidents);
    }

    [HttpGet("{incidentId}")]
    public ActionResult<IncidentDto> GetIncidentById([FromRoute] Guid incidentId)
    {
        var incident = _incidentService.GetIncidentById(incidentId);
        return Ok(incident);
    }

    [HttpPut("{incidentId}")]
    public IActionResult UpdateIncident([FromRoute] Guid incidentId, [FromBody] IncidentDto dto)
    {
        _incidentService.UpdateIncident(incidentId, dto);
        return NoContent();
    }

    [HttpDelete("{incidentId}")]
    public IActionResult DeleteIncident([FromRoute] Guid incidentId)
    {
        _incidentService.DeleteIncident(incidentId);
        return NoContent();
    }
}
