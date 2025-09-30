namespace Domain;

public class SpecialEventTicket : Ticket
{
    private readonly HashSet<Attraction> _includedAttractions = [];

    public IEnumerable<Attraction> IncludedAttractions => _includedAttractions;

    public int IncludedAttractionsCount => _includedAttractions.Count;

    public Guid EventId { get; set; } = Guid.Empty;

    public void AddAttraction(Attraction attraction)
    {
        _includedAttractions.Add(attraction);
    }

    public void RemoveAttraction(Attraction attraction)
    {
        _includedAttractions.Remove(attraction);
    }

    public bool IncludesAttraction(Attraction attraction)
    {
        return _includedAttractions.Contains(attraction);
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
