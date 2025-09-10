using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Event;
using DTOs.Response.Event;
using Services.Interfaces;

namespace Services;

public class EventService(IRepository<Event> eventRepository, IMapper mapper) : IEventService
{
    private readonly IMapper _mapper = mapper;

    public IEnumerable<EventSummaryDTO> GetEventSummariesList()
    {
        return _mapper.Map<IEnumerable<EventSummaryDTO>>(eventRepository.GetAll());
    }

    public Guid RegisterEvent(EventCreationDTO dto)
    {
        var @event = _mapper.Map<Event>(dto);
        eventRepository.Add(@event);
        eventRepository.Save();
        return @event.EventId;
    }

    public EventSummaryDTO GetEventSummaryById(Guid eventId)
    {
        return _mapper.Map<EventSummaryDTO>(eventRepository.GetById(eventId));
    }

    public void DeleteEvent(Guid eventId)
    {
        eventRepository.Delete(eventId);
        eventRepository.Save();
    }
}
