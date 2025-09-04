namespace Domain;

public class Event
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date => DateTime.Today;
}
