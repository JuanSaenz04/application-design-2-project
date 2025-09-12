using Domain;
using DTOs.Request.Event;
using DTOs.Response.Event;

namespace Services.Mapping;

public class EventProfile : AutoMapper.Profile
{
    public EventProfile()
    {
        CreateMap<Event, EventSummaryDTO>();
        CreateMap<Event, EventDetailDTO>();
        CreateMap<EventCreationDTO, Event>();
    }
}
