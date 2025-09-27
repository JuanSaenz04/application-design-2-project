namespace Services.Exceptions;

public class AuthorizationException(string message) : Exception(message)
{
}
