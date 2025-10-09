namespace Services.Exceptions;

public class InvalidMembershipLevelException(string membershipLevel)
    : Exception($"Invalid membership level: {membershipLevel}")
{
}
