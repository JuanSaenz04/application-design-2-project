namespace Domain;

public class Visit
{
    public DateTime EntryTime { get; set; } = DateTime.Today;
    public DateTime ExitTime { get; set; } = DateTime.Today;
    public Attraction AttractionVisited { get; set; } = new Attraction();
    public Ticket TicketUsed { get; set; } = new Ticket
    {
        OwnerId = Guid.Empty,
        Owner = null
    };
    public User Visitor { get; set; } = new User(default, default, "default@gmail.com", "default");
    public Guid UserId { get; set; } = Guid.Empty;

    public Visit()
    {
    }

    public Visit(DateTime entryTime, DateTime exitTime, Attraction attractionVisited, Ticket ticketUsed)
    {
        EntryTime = entryTime;
        ExitTime = exitTime;
        AttractionVisited = attractionVisited;
        TicketUsed = ticketUsed;
    }
}
