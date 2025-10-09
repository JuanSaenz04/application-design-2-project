using Domain;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;

namespace Services.Mapping;

public class TicketProfile : AutoMapper.Profile
{
    public TicketProfile()
    {
        CreateMap<Ticket, TicketSummaryDTO>().Include<SpecialEventTicket, TicketSummaryDTO>();
        CreateMap<SpecialEventTicket, TicketSummaryDTO>();
        CreateMap<Ticket, TicketDetailDTO>();
        CreateMap<SpecialEventTicket, TicketDetailDTO>();
        CreateMap<TicketCreationDTO, Ticket>();
        CreateMap<SpecialTicketCreationDTO, SpecialEventTicket>();
    }
}
