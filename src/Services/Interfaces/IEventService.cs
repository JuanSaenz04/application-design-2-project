using DTOs.Response.Event;

namespace Services.Interfaces;

public interface IEventService
{
    public IEnumerable<EventSummaryDTO> GetEventSummariesList();
    public Guid RegisterEvent(string name, DateTime date, TimeSpan time, int capacity, int adittionalCost);
    public EventSummaryDTO GetEventSummaryById(Guid eventId);
    public void DeleteEvent(Guid eventId);
}
