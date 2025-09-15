using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class UserRepository(SqlContext context) : IRepository<User>
{
    private readonly SqlContext _context = context;

    public void Add(User entity)
    {
        _context.Users.Add(entity);
    }

    public void Delete(Guid id)
    {
        var user = _context.Users.Find(id);
        if (user is not null)
        {
            _context.Users.Remove(user);
        }
    }

    public IEnumerable<User> GetAll(Func<User, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Users
                .Include(u => u.Roles);
        }

        return _context.Users
            .Include(u => u.Roles)
            .Where(predicate);
    }

    public User? GetById(Guid id)
    {
        return GetAll(u => u.UserId == id).FirstOrDefault();
    }

    public void Update(User entity)
    {
        _context.Users.Update(entity);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
