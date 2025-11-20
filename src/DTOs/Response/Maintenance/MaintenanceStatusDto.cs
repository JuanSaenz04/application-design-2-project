namespace DTOs.Response.Maintenance;

public class MaintenanceStatusDto
{
    public bool IsUnderMaintenance { get; set; }
    public Guid AttractionId { get; set; }
}
