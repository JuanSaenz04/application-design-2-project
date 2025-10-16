namespace DTOs.Response.Maintenance;

public class MaintenanceDto
{
    public Guid Id { get; set; }
    public Guid AttractionId { get; set; }
    public string AttractionName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset ScheduledStart { get; set; }
    public DateTimeOffset ScheduledEnd { get; set; }
    public TimeSpan EstimatedDuration { get; set; }
    public Guid? GeneratedIncidentId { get; set; }
}