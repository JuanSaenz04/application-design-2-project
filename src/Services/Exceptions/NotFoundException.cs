namespace Services.Exceptions;

public class NotFoundException<TEntity>(object key)
    : Exception($"The '{typeof(TEntity).Name}' with key '{key}' was not found."), INotFoundException
    where TEntity : class
{
}
