namespace DataAccess.Interfaces;

public interface IRepository<T>
    where T : class
{
    IEnumerable<T> GetAll(Func<T, bool>? predicate = null);
    T? GetById(Guid id);
    void Add(T entity);
    void Update(T entity);
    void Delete(Guid id);
    void Save();
}
