using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class UserRepository(SqlContext context) : IRepository<User>
{
    private readonly SqlContext _context = context;

    public void Add(User entity)
    {
        _context.Users.Add(entity);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var user = _context.Users.Find(id);
        if(user is not null)
        {
            _context.Users.Remove(user);
        }

        _context.SaveChanges();
    }

    public IEnumerable<User> GetAll(Func<User, bool>? predicate = null)
    {
        if(predicate is null)
        {
            return _context.Users;
        }

        return _context.Users.Where(predicate);
    }

    public User? GetById(Guid id)
    {
        return _context.Users.Find(id);
    }

    public void Update(User entity)
    {
        _context.Users.Update(entity);
        _context.SaveChanges();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
