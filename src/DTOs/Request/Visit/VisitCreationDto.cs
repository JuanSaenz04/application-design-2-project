using System.ComponentModel.DataAnnotations;

public class VisitCreationDto
{
    [Required]
    public Guid AttractionId { get; set; }
    [Required]
    public Guid TicketId { get; set; }
}
