namespace Services.Exceptions;

public class EventCapacityExceededException() : Exception("Event has reached max capacity"), IConflictException
{
}
