namespace Services.Exceptions;

public class UniqueConstraintViolatedException<T>(string identifier)
    : Exception($"The entity of type '{typeof(T).Name}' with identifier '{identifier}' already exists."), IConflictException
    where T : class
{
}
