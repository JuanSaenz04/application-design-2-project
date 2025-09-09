using AutoMapper;
using DataAccess.Interfaces;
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
}
