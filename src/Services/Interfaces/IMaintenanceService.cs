using DTOs.Request.Maintenance;
using DTOs.Response.Maintenance;

namespace Services.Interfaces;

public interface IMaintenanceService
{
    Guid ScheduleMaintenance(MaintenanceCreationDto dto);
    MaintenanceDto GetMaintenanceById(Guid id);
    IEnumerable<MaintenanceDto> GetAllMaintenances();
    IEnumerable<MaintenanceDto> GetMaintenancesByAttraction(Guid attractionId);
    MaintenanceStatusDto IsAttractionUnderMaintenance(Guid attractionId);
}
