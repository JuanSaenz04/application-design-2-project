using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;
using Services.Interfaces;

namespace Services;

public class TicketService(IRepository<Ticket> ticketRepository, IMapper mapper) : ITicketService
{
    public IEnumerable<TicketSummaryDTO> GetTickets(Guid userId)
    {
        return mapper.Map<IEnumerable<TicketSummaryDTO>>(ticketRepository.GetAll().Where(t => t.OwnerId == userId));
    }

    public Guid BuyTicket(TicketCreationDTO dto, Guid userId)
    {
        var ticket = mapper.Map<Ticket>(dto);
        ticket.OwnerId = userId;
        ticketRepository.Add(@ticket);
        ticketRepository.Save();
        return ticket.TicketId;
    }
}
