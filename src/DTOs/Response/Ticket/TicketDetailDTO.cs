using Domain.Enums;

namespace DTOs.Response.Ticket;

public record TicketDetailDTO(
    Guid TicketId,
    Guid OwnerId,
    DateTimeOffset VisitDate,
    TicketType Type,
    int PointMultipler
);
