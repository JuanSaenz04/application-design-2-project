namespace Services.Exceptions;

public class AttractionAccessDeniedException : Exception
{
    public AttractionAccessDeniedException()
        : base("Access to attraction denied")
    {
    }

    public AttractionAccessDeniedException(string message)
        : base(message)
    {
    }
}
