using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Response.Event;
using Services.Interfaces;

namespace Services;

public class EventService(IEventRepository eventRepository, IMapper mapper) : IEventService
{
    private readonly IEventRepository _eventRepository = eventRepository;
    private readonly IMapper _mapper = mapper;

    public IEnumerable<EventSummaryDTO> GetEventSummariesList()
    {
        return _mapper.Map<IEnumerable<EventSummaryDTO>>(_eventRepository.GetAll());
    }

    public Guid RegisterEvent(string name, DateTime date, TimeSpan time, int capacity, int adittionalCost)
    {
        var _event = new Event(name, date, time, capacity, adittionalCost);
        _eventRepository.Add(_event);
        _eventRepository.Save();
        return _event.Id;
    }

    public EventSummaryDTO GetEventSummaryById(Guid eventId)
    {
        return _mapper.Map<EventSummaryDTO>(_eventRepository.GetById(eventId));
    }

    public void DeleteEvent(Guid eventId)
    {
        _eventRepository.Delete(eventId);
        _eventRepository.Save();
    }
}
