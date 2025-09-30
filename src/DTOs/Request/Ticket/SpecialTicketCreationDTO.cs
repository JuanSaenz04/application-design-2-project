namespace DTOs.Request.Ticket;

public class SpecialTicketCreationDTO
{
    public DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
    public Guid EventId { get; init; } = Guid.Empty;
}
