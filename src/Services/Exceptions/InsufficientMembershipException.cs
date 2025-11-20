namespace Services.Exceptions;

public class InsufficientMembershipException() : Exception("User does not have the membership level required to trade for reward"), IConflictException
{
}
