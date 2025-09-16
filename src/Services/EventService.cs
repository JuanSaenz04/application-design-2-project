using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Event;
using DTOs.Response.Event;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class EventService(IRepository<Event> eventRepository, IMapper mapper) : IEventService
{
    private readonly IMapper _mapper = mapper;

    public IEnumerable<EventSummaryDTO> GetEvents()
    {
        return _mapper.Map<IEnumerable<EventSummaryDTO>>(eventRepository.GetAll());
    }

    public Guid AddEvent(EventCreationDTO dto)
    {
        var @event = _mapper.Map<Event>(dto);
        eventRepository.Add(@event);
        eventRepository.Save();
        return @event.EventId;
    }

    public EventDetailDTO GetEventById(Guid eventId)
    {
        var @event = eventRepository.GetById(eventId) ?? throw new NotFoundException<Event>(eventId);
        return mapper.Map<EventDetailDTO>(@event);
    }

    public void DeleteEvent(Guid eventId)
    {
        var @event = eventRepository.GetById(eventId);
        if (@event is null)
        {
            throw new NotFoundException<Event>(eventId);
        }

        eventRepository.Delete(eventId);
        eventRepository.Save();
    }
}
