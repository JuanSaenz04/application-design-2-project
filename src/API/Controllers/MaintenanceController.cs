using API.Filters;
using DTOs.Request.Maintenance;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("maintenances")]

public class MaintenanceController(IMaintenanceService maintenanceService) : ControllerBase
{
    private readonly IMaintenanceService _maintenanceService = maintenanceService;

    [HttpGet]
    [RoleAuthorize(Roles = "Administrator, Operator")]
    public ActionResult GetAllMaintenances()
    {
        var maintenances = _maintenanceService.GetAllMaintenances();
        return Ok(maintenances);
    }

    [HttpGet("{id}")]
    [RoleAuthorize(Roles = "Administrator, Operator")]
    public ActionResult GetMaintenanceById([FromRoute] Guid id)
    {
        var maintenance = _maintenanceService.GetMaintenanceById(id);
        return Ok(maintenance);
    }

    [HttpGet("under-maintenance")]
    [RoleAuthorize(Roles = "Administrator, Operator")]
    public ActionResult IsAttractionUnderMaintenance([FromQuery] Guid? attractionId = null)
    {
        var result = _maintenanceService.IsAttractionUnderMaintenance(attractionId!.Value);
        return Ok(result);
    }

    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult ScheduleMaintenance([FromBody] MaintenanceCreationDto dto)
    {
        var maintenanceId = _maintenanceService.ScheduleMaintenance(dto);
        return CreatedAtAction(nameof(GetMaintenanceById), new { id = maintenanceId }, new { maintenanceId });
    }
}
