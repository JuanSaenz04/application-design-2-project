namespace Domain;

public class Event
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public TimeSpan Time { get; set; } = TimeSpan.Zero;
    public int Capacity { get; set; } = 0;
    public int AdditionalCost { get; set; } = 0;
    public List<Attraction> Attractions { get; } = [];
    public Guid EventId { get; set; } = Guid.Empty;

    public Event()
    {
    }

    public Event(string name, DateTime date, TimeSpan time, int capacity, int additionalCost)
    {
        Name = name;
        Date = date;
        Time = time;
        Capacity = capacity;
        AdditionalCost = additionalCost;
    }

    public void AddAttraction(Attraction attraction)
    {
        if (!Attractions.Contains(attraction))
        {
            Attractions.Add(attraction);
        }
    }

    public void DeleteAttraction(Attraction attraction)
    {
        Attractions.Remove(attraction);
    }
}
