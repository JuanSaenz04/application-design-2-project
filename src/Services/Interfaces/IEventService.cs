using DTOs.Request.Event;
using DTOs.Response.Event;

namespace Services.Interfaces;

public interface IEventService
{
    public IEnumerable<EventSummaryDTO> GetEvents();
    public Guid AddEvent(EventCreationDTO dto);
    public EventSummaryDTO GetEventById(Guid eventId);
    public void DeleteEvent(Guid eventId);
}
