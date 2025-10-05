using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Attraction;
using DTOs.Request.Event;
using DTOs.Response.Attraction;
using DTOs.Response.Event;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class EventService(IRepository<Event> eventRepository, IRepository<Attraction> attractionRepository, IMapper mapper) : IEventService
{
    public IEnumerable<EventSummaryDTO> GetEvents()
    {
        return mapper.Map<IEnumerable<EventSummaryDTO>>(eventRepository.GetAll());
    }

    public Guid AddEvent(EventCreationDTO dto)
    {
        var @event = mapper.Map<Event>(dto);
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

    public IEnumerable<AttractionSummaryEventDTO> GetAttractions(Guid eventId)
    {
        var @event = eventRepository.GetById(eventId) ?? throw new NotFoundException<Event>(eventId);
        return mapper.Map<IEnumerable<AttractionSummaryEventDTO>>(@event.Attractions);
    }

    public void AddAttraction(Guid eventId, AttractionIdDTO dto)
    {
        var @event = eventRepository.GetById(eventId) ?? throw new NotFoundException<Event>(eventId);
        var attraction = attractionRepository.GetById(dto.AttractionId) ?? throw new NotFoundException<Attraction>(dto.AttractionId);
        @event.Attractions.Add(attraction);
        eventRepository.Save();
    }

    public void DeleteAttraction(Guid eventId, Guid attractionId)
    {
        var @event = eventRepository.GetById(eventId) ?? throw new NotFoundException<Event>(eventId);
        var attraction = attractionRepository.GetById(attractionId) ?? throw new NotFoundException<Attraction>(attractionId);
        @event.Attractions.Remove(attraction);
        eventRepository.Save();
    }
}
