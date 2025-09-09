namespace Services.Mapping;

public class EventProfile : AutoMapper.Profile
{
    public EventProfile()
    {
        CreateMap<Domain.User, DTOs.Response.Event.EventSummaryDTO>();
    }
}
