namespace Services.Exceptions;

public class EventCapacityExceededException : Exception
{
    public EventCapacityExceededException()
        : base("Event has reached max capacity")
    {
    }

    public EventCapacityExceededException(string message)
        : base(message)
    {
    }
}
