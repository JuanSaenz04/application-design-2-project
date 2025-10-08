using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Ticket;

public class SpecialTicketCreationDTO
{
    [Required]
    public DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
    [Required]
    public required Guid EventId { get; init; } = Guid.Empty;
}
