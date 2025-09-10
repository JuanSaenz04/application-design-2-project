namespace Domain;

public class Incident(string reason)
{
    public string Reason { get; set; } = reason;
    public bool IsActive { get; set; } = true;

    public Guid IncidentId { get; set; } = Guid.Empty;
}
