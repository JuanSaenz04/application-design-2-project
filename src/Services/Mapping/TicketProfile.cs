using Domain;
using DTOs.Response.Ticket;

namespace Services.Mapping;

public class TicketProfile : AutoMapper.Profile
{
    public TicketProfile()
    {
        CreateMap<Ticket, TicketSummaryDTO>();
    }
}
