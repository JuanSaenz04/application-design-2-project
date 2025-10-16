namespace Services.Exceptions;

public class NoRewardsLeftException() : Exception("There are no rewards left to trade"), IConflictException
{
}
