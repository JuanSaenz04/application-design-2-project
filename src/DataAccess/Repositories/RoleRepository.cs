using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class RoleRepository(SqlContext context) : IRepository<Role>
{
    public void Add(Role entity)
    {
        context.Roles.Add(entity);
    }

    public void Delete(Guid id)
    {
        var role = context.Roles.Find(id);
        if (role is not null)
        {
            context.Roles.Remove(role);
        }
    }

    public IEnumerable<Role> GetAll(Func<Role, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return context.Roles;
        }

        return context.Roles.Where(predicate);
    }

    public Role? GetById(Guid id)
    {
        return context.Roles.Find(id);
    }

    public void Save()
    {
        context.SaveChanges();
    }

    public void Update(Role entity)
    {
        context.Roles.Update(entity);
    }
}
