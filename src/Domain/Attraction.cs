namespace Domain;

public class Attraction
{
    private string _name = string.Empty;
    private int _capacity;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name is required.");
            _name = value;
        }
    }
    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Capacity), "Capacity must be greater than zero.");
            _capacity = value;
        }
    }

    public int MinimumAge { get; set; }
}