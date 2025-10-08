namespace DTOs.Request.Ticket;

public class TicketCreationDTO
{
    public required DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
}
