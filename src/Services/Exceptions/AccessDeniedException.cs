namespace Services.Exceptions;

public class AccessDeniedException : Exception
{
    public AccessDeniedException()
        : base("Access denied")
    {
    }

    public AccessDeniedException(string message)
        : base(message)
    {
    }
}
