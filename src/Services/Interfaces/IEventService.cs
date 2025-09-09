using DTOs.Response.Event;

namespace Services.Interfaces;

public interface IEventService
{
    public IEnumerable<EventSummaryDTO> GetEventSummariesList();
    public void RegisterEvent(string name, DateTime date, TimeSpan time, int capacity, int adittionalCost);
}
