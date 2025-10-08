namespace DTOs.Request.Ticket;

public class SpecialTicketCreationDTO
{
    public required DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
    public required Guid EventId { get; init; } = Guid.Empty;
}
