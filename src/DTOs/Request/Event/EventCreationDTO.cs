namespace DTOs.Request.Event;

public class EventCreationDTO(string eventName, DateTime eventDate, TimeSpan time, int capacity, int additionalCost)
{
    public string Name { get; set; } = eventName;
    public DateTime Date { get; set; } = eventDate;
    public TimeSpan Time { get; set; } = time;
    public int Capacity { get; set; } = capacity;
    public int AdditionalCost { get; set; } = additionalCost;
}
