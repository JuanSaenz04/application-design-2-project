using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Event;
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

    public Guid RegisterEvent(EventCreationDTO dto)
    {
        var _event = _mapper.Map<Event>(dto);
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
