using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
namespace API.Controllers;

[ApiController]
[Route("incidents")]
public class IncidentController(IIncidentService incidentService) : ControllerBase
{
}
