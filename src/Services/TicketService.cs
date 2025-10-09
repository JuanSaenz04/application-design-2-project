using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using Domain.Enums;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;
using Services.Exceptions;
using Services.Interfaces;

namespace Services;

public class TicketService(IRepository<Ticket> ticketRepository, IRepository<Event> eventRepository, IMapper mapper) : ITicketService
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

    public Guid BuySpecialTicket(SpecialTicketCreationDTO dto, Guid userId)
    {
        var soldTickets = GetSpecialEventTicketsSold(dto.EventId);
        var @event = eventRepository.GetById(dto.EventId) ?? throw new NotFoundException<Event>(dto.EventId);
        if (@event.Capacity <= soldTickets.Count)
        {
            throw new EventCapacityExceededException();
        }

        var ticket = mapper.Map<SpecialEventTicket>(dto);
        ticket.OwnerId = userId;
        ticketRepository.Add(ticket);
        ticketRepository.Save();
        return ticket.TicketId;
    }

    public TicketDetailDTO GetTicketById(Guid ticketId, Guid userId)
    {
        var ticket = ticketRepository.GetById(ticketId) ?? throw new NotFoundException<Ticket>(ticketId);
        if (ticket.OwnerId != userId)
        {
            throw new NotFoundException<Ticket>(ticketId);
        }

        return mapper.Map<TicketDetailDTO>(ticket);
    }

    public Guid? CreateNFC(Guid userId)
    {
        if (ticketRepository.GetAll(t => t.OwnerId == userId && t.Type == TicketType.NFC).Any())
        {
            return null;
        }

        var ticket = new Ticket()
        {
            OwnerId = userId,
            Type = TicketType.NFC
        };

        ticketRepository.Add(ticket);
        ticketRepository.Save();

        return ticket.TicketId;
    }

    private List<SpecialEventTicket> GetSpecialEventTicketsSold(Guid eventId)
    {
        return ticketRepository.GetAll().OfType<SpecialEventTicket>().Where(t => t.EventId == eventId).ToList();
    }
}
