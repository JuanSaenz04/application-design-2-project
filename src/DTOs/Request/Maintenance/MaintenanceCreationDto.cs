    using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Maintenance;

public class MaintenanceCreationDto
{
    [Required]
    public Guid AttractionId { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTimeOffset ScheduledStart { get; set; }

    [Required]
    public TimeSpan EstimatedDuration { get; set; }
}
