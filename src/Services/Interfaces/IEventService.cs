using DTOs.Request.Attraction;
using DTOs.Request.Event;
using DTOs.Response.Attraction;
using DTOs.Response.Event;

namespace Services.Interfaces;

public interface IEventService
{
    public IEnumerable<EventSummaryDTO> GetEvents();
    public Guid AddEvent(EventCreationDTO dto);
    public EventDetailDTO GetEventById(Guid eventId);
    public void DeleteEvent(Guid eventId);
    public IEnumerable<AttractionSummaryEventDTO> GetAttractions(Guid eventId);
    public void AddAttraction(Guid eventId, AttractionIdDTO dto);
    public void DeleteAttraction(Guid eventId, Guid attractionId);
}
