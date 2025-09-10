using AutoMapper;
using DataAccess.Interfaces;
using Domain;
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

    public Guid RegisterEvent(string name, DateTime date, TimeSpan time, int capacity, int adittionalCost)
    {
        var @event = new Event(name, date, time, capacity, adittionalCost);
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
