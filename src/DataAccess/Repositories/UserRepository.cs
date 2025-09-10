using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class UserRepository(SqlContext context) : IUserRepository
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

    public Administrator? GetAdminById(Guid id)
    {
        return _context.Users.OfType<Administrator>().FirstOrDefault(a => a.UserId == id);
    }

    public IEnumerable<User> GetAll()
    {
        return _context.Users;
    }

    public IEnumerable<Administrator> GetAllAdmins()
    {
        return _context.Users.OfType<Administrator>();
    }

    public User? GetById(Guid id)
    {
        return _context.Users.Find(id);
    }

    public Operator? GetOperatorById(Guid id)
    {
        return _context.Users.OfType<Operator>().FirstOrDefault(o => o.UserId == id);
    }

    public Visitor? GetVisitorById(Guid id)
    {
        return _context.Users.OfType<Visitor>().FirstOrDefault(v => v.UserId == id);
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
