namespace Domain;

public class Maintenance
{
    public Guid Id { get; set; }
    public Attraction? Attraction { get; set; }
    public Guid? AttractionId { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset ScheduledStart { get; set; } = DateTimeOffset.Now;
    public TimeSpan EstimatedDuration { get; set; } = TimeSpan.Zero;
    public Guid? IncidentId { get; set; }
    public Incident? Incident { get; set; }
    public DateTimeOffset ScheduledEnd => ScheduledStart.Add(EstimatedDuration);
}
