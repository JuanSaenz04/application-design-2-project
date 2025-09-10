namespace DTOs.Request.Event;

public class EventCreationDTO
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public TimeSpan Time { get; set; } = TimeSpan.Zero;
    public int Capacity { get; set; } = 0;
    public int AdditionalCost { get; set; } = 0;

    public EventCreationDTO(string eventName, DateTime eventDate, TimeSpan time, int capacity, int additionalCost)
    {
       Name = eventName;
       Date = eventDate;
       Time = time;
       Capacity = capacity;
       AdditionalCost = additionalCost;
    }
}
