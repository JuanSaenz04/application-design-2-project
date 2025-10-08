using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Ticket;

public class TicketCreationDTO
{
    [Required]
    public DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
}
