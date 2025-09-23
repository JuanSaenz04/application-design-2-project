namespace DTOs.Response.Ticket;

public class TicketSummaryDTO
{
    public Guid TicketId { get; set; } = Guid.Empty;
    public DateTimeOffset VisitDate { get; set; } = DateTimeOffset.Now;
}
