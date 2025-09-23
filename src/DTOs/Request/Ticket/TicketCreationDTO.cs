using Domain.Enums;

namespace DTOs.Request.Ticket;

public class TicketCreationDTO
{
    public DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
    public TicketType Type { get; set; } = TicketType.QR;
}
