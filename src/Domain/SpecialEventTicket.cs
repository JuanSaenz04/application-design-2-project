namespace Domain;

public class SpecialEventTicket : Ticket
{
    public required Event Event { get; set; }
    public Guid EventId { get; set; }

    private bool IncludesAttraction(Attraction attraction)
    {
        return Event.ContainsAttraction(attraction);
    }

    public override bool ProvidesAccessToAttraction(Attraction attraction)
    {
        return IncludesAttraction(attraction);
    }

    public override int PointMultipler(Attraction attraction)
    {
        return IncludesAttraction(attraction) ? 3 : 1;
    }
}
