namespace Services.Exceptions;

public class DuplicateEmailException(string email) : Exception($"The email address '{email}' is already in use.")
{
}
