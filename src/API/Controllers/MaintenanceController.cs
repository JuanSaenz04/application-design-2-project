using API.Filters;
using DTOs.Request.Maintenance;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("maintenances")]
[Produces("application/json")]
public class MaintenanceController(IMaintenanceService maintenanceService) : ControllerBase
{
    private readonly IMaintenanceService _maintenanceService = maintenanceService;

    /// <summary>
    /// Obtiene todas las tareas de mantenimiento.
    /// </summary>
    /// <returns>La lista de tareas de manteniemiento.</returns>
    /// <response code="200">Lista de tareas de mantenimiento obtenida exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpGet]
    [RoleAuthorize(Roles = "Administrator, Operator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult GetAllMaintenances()
    {
        var maintenances = _maintenanceService.GetAllMaintenances();
        return Ok(maintenances);
    }

    /// <summary>
    /// Obtiene una tarea de mantenimiento por su ID.
    /// </summary>
    /// <param name="id">El ID de la tarea de mantenimiento a obtener.</param>
    /// <returns>El detalle del mantenimiento.</returns>
    /// <response code="200">Tarea de mantenimiento obtenida exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Tarea de mantenimiento no encontrada.</response>
    [HttpGet("{id}")]
    [RoleAuthorize(Roles = "Administrator, Operator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult GetMaintenanceById([FromRoute] Guid id)
    {
        var maintenance = _maintenanceService.GetMaintenanceById(id);
        return Ok(maintenance);
    }

    /// <summary>
    /// Verifica si una atracción está en mantenimiento.
    /// </summary>
    /// <param name="attractionId">El id de la atracción.</param>
    /// <returns>Booleano indicando si la atracción se encuentra en manenimiento. </returns>
    /// <response code="200">Estado de mantenimiento obtenido exitosamente.</response>
    /// <response code="400">Formato de ID de atracción inválido.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpGet("under-maintenance")]
    [RoleAuthorize(Roles = "Administrator, Operator")]
    public ActionResult IsAttractionUnderMaintenance([FromQuery] Guid? attractionId = null)
    {
        var result = _maintenanceService.IsAttractionUnderMaintenance(attractionId!.Value);
        return Ok(result);
    }

    /// <summary>
    /// Programa una nueva tarea de mantenimiento.
    /// </summary>
    /// <param name="dto">Los datos de la tarea de mantenimiento a programar.</param>
    /// <returns>El id de la tarea de mantenimiento creada.</returns>
    /// <response code="201">Tarea de mantenimiento creada exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">Atracción no encontrada.</response>
    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult ScheduleMaintenance([FromBody] MaintenanceCreationDto dto)
    {
        var maintenanceId = _maintenanceService.ScheduleMaintenance(dto);
        return CreatedAtAction(nameof(GetMaintenanceById), new { id = maintenanceId }, new { maintenanceId });
    }
}
