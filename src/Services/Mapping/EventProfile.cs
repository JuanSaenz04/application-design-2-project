namespace Services.Mapping;

public class EventProfile : AutoMapper.Profile
{
    public EventProfile()
    {
        CreateMap<Domain.Event, DTOs.Response.Event.EventSummaryDTO>();
    }
}
