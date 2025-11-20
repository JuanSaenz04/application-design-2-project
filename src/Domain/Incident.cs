namespace Domain;

public class Incident(string reason)
{
    public string Reason { get; set; } = reason;
    public bool IsActive { get; set; } = true;

    public Guid IncidentId { get; set; } = Guid.Empty;
    public DateTimeOffset? ActiveFrom { get; set; }
    public DateTimeOffset? ActiveUntil { get; set; }
    public ICollection<Maintenance> Maintenances { get; set; } = [];

    public bool IsActiveAt(DateTimeOffset currentTime)
    {
        if (ActiveFrom.HasValue || ActiveUntil.HasValue)
        {
            if (ActiveFrom.HasValue && currentTime < ActiveFrom.Value)
            {
                return false;
            }

            if (ActiveUntil.HasValue && currentTime >= ActiveUntil.Value)
            {
                return false;
            }

            return true;
        }

        return IsActive;
    }
}
