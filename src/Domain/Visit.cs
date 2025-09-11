namespace Domain;

public class Visit
{
    public DateTime EntryTime { get; set; } = DateTime.Today;
    public DateTime ExitTime { get; set; } = DateTime.Today;
    public Attraction AttractionVisited { get; set; } = new Attraction();
    public Ticket TicketUsed { get; set; }
    public User Visitor { get; set; } = new User("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today);
    public Guid UserId { get; set; } = Guid.Empty;

    public Visit(Ticket ticketUsed)
    {
        TicketUsed = ticketUsed;
    }

    public Visit(DateTime entryTime, DateTime exitTime, Attraction attractionVisited, Ticket ticketUsed)
    {
        EntryTime = entryTime;
        ExitTime = exitTime;
        AttractionVisited = attractionVisited;
        TicketUsed = ticketUsed;
    }
}
