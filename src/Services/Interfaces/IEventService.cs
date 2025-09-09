using DTOs.Response.Event;

namespace Services.Interfaces;

public interface IEventService
{
    public IEnumerable<EventSummaryDTO> GetEventSummariesList();
}
