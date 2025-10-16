namespace DTOs.Response.Incident;

public class IncidentDto
{
    public Guid IncidentId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTimeOffset? ActiveFrom { get; set; }
    public DateTimeOffset? ActiveUntil { get; set; }
}
