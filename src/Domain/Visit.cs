using System.Diagnostics.CodeAnalysis;

namespace Domain;

public class Visit
{
    public Guid VisitId { get; set; }
    public DateTimeOffset EntryTime { get; set; } = DateTime.Today;
    public DateTimeOffset? ExitTime { get; set; } = DateTime.Today;
    public Attraction AttractionVisited { get; set; } = new Attraction();
    public required Ticket TicketUsed { get; set; }
    public Guid TicketId { get; set; }
    public required User Visitor { get; set; }
    public Guid UserId { get; set; } = Guid.Empty;
    public bool AccountedForPoints { get; set; } = false;

    private Visit()
    {
    }

    [SetsRequiredMembers]
    public Visit(DateTimeOffset entryTime, DateTimeOffset? exitTime, Attraction attractionVisited, Ticket ticketUsed, User visitor)
        : this()
    {
        EntryTime = entryTime;
        ExitTime = exitTime;
        AttractionVisited = attractionVisited;
        TicketUsed = ticketUsed;
        Visitor = visitor;
    }
}
