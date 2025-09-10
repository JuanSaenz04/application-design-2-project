namespace DTOs.Response.Event;

public class EventSummaryDTO
{
    public Guid EventId { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
}
