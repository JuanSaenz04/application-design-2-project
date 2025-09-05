namespace Domain;

public class Visit
{
    public DateTime EntryTime { get; set; } = DateTime.Today;
    public DateTime ExitTime { get; set; } = DateTime.Today;
    public Attraction AttractionVisited { get; set; } = new Attraction();
    public required Ticket TicketUsed { get; set; }
}
