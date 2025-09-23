using Domain.Enums;

namespace Domain;

public class Ticket
{
    public Guid TicketId { get; set; } = Guid.Empty;
    public required Guid OwnerId { get; set; }
    public required User Owner { get; init; }
    public DateTimeOffset VisitDate { get; init; } = DateTimeOffset.Now;
    public TicketType Type { get; set; } = TicketType.QR;

    public virtual bool ProvidesAccessToAttraction(Attraction attraction) => true;
    public virtual int PointMultipler(Attraction attraction) => 1;
}
