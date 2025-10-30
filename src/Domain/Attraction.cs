namespace Domain;

public class Attraction
{
    private string _name = string.Empty;
    private int _capacity;
    private int _minimumAge;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name is required.");
            }

            _name = value;
        }
    }

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Capacity), "Capacity must be greater or equal than zero.");
            }

            if (value < Occupancy)
            {
                throw new ArgumentOutOfRangeException(nameof(Capacity), "Capacity cannot be set below current occupancy.");
            }

            _capacity = value;
        }
    }

    public int MinimumAge
    {
        get => _minimumAge;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(MinimumAge), "Minimum age cannot be negative.");
            }

            _minimumAge = value;
        }
    }

    public string? Description { get; set; }

    public AttractionType Type { get; set; } = AttractionType.RollerCoaster;

    public int Occupancy => Visits.Where(v => v.ExitTime is null).Count();

    public int RemainingCapacity => Math.Max(0, Capacity - Occupancy);
    public bool HasActiveIncident => Incidents.Any(i => i.IsActiveAt(DateTimeOffset.Now));
    public bool IsActive { get; set; } = true;
    public ICollection<Incident> Incidents { get; } = [];
    public Guid AttractionId { get; set; } = Guid.Empty;
    public ICollection<Visit> Visits { get; set; } = [];
    public Attraction()
    {
    }

    public Attraction(string name, AttractionType type, int capacity, int minimumAge, string description)
    {
        Name = name;
        Capacity = capacity;
        MinimumAge = minimumAge;
        Type = type;
        Description = description;
    }

    public bool HasActiveIncidentAt(DateTimeOffset currentTime)
    {
        return Incidents.Any(i => i.IsActiveAt(currentTime));
    }

    public bool TryEnter(DateTimeOffset currentTime)
    {
        if (!IsActive || HasActiveIncidentAt(currentTime) || RemainingCapacity == 0)
        {
            return false;
        }

        return true;
    }

    public void AddIncident(Incident incident)
    {
        if (Incidents.Any(i => i.Reason == incident.Reason))
        {
            throw new ArgumentException("Incident already exists.");
        }

        Incidents.Add(incident);
    }

    public void RemoveIncident(Incident incident)
    {
        Incidents.Remove(incident);
    }
}
