namespace Domain;

public class Attraction
{
    private string _name = string.Empty;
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

    public int Capacity { get; set; }
}