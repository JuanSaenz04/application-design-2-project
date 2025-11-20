namespace Services.Exceptions;

public class NotEnoughPointsException() : Exception("User does not have enough points to trade for reward"), IConflictException
{
}
