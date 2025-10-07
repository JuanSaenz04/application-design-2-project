namespace Services.Exceptions;

public class MissingBirthDateException()
    : Exception("BirthDate must be provided for Visitor role.")
{
}
