namespace Domain;

public class Attraction
{
    private string _name = string.Empty;
    private int _capacity;
    private int _minimumAge;
    private int _occupancy;

    public string Name
    {
        get => _name;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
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
            if(value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Capacity), "Capacity must be greater or equal than zero.");
            }

            _capacity = value;
            RemainingCapacity = Math.Max(0, Capacity - Occupancy);
        }
    }

    public int MinimumAge
    {
        get => _minimumAge;
        set
        {
            if(value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(MinimumAge), "Minimum Age cannot be negative.");
            }

            _minimumAge = value;
        }
    }

    public string? Description { get; set; }

    public AttractionType Type { get; set; } = AttractionType.RollerCoaster;

    public int Occupancy
    {
        get => _occupancy;
        set
        {
            if (value > Capacity)
            {
                throw new ArgumentOutOfRangeException(nameof(Occupancy), "Occupancy cannot exceed Capacity.");
            }

            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Occupancy), "Occupancy cannot be Negative.");
            }

            _occupancy = value;
            RemainingCapacity = Math.Max(0, Capacity - Occupancy);
        }
    }

    public int RemainingCapacity { get; private set; }

    public Attraction()
    {
    }

    public Attraction(string name, AttractionType type, int capacity, int minimumAge, string descrpition)
    {
        Name = name;
        Capacity = capacity;
        MinimumAge = minimumAge;
        Type = type;
        Description = descrpition;
        RemainingCapacity = Capacity;
    }
}
