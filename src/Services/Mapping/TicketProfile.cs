using Domain;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;

namespace Services.Mapping;

public class TicketProfile : AutoMapper.Profile
{
    public TicketProfile()
    {
        CreateMap<Ticket, TicketSummaryDTO>();
        CreateMap<Ticket, TicketDetailDTO>();
        CreateMap<TicketCreationDTO, Ticket>();
    }
}
