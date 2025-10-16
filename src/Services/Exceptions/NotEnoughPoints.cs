namespace Services.Exceptions;

public class NotEnoughPoints() : Exception("User does not have enough points to trade for reward"), IConflictException
{
}
