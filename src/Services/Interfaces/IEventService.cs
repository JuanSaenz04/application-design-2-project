using DTOs.Request.Event;
using DTOs.Response.Event;

namespace Services.Interfaces;

public interface IEventService
{
    public IEnumerable<EventSummaryDTO> GetEventSummariesList();
    public Guid RegisterEvent(EventCreationDTO dto);
    public EventSummaryDTO GetEventSummaryById(Guid eventId);
    public void DeleteEvent(Guid eventId);
}
