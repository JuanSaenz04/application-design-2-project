using DTOs.Response.Ticket;

namespace Services.Interfaces;

public interface ITicketService
{
    public IEnumerable<TicketSummaryDTO> GetTickets(Guid userId);
}
