namespace DTOs.Response.Ticket;

public record TicketDetailDTO(
    Guid TicketId,
    Guid OwnerId,
    DateTimeOffset VisitDate,
    string Type,
    Guid? EventId = null
);
