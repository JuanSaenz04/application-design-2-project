using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class MaintenanceRepository(SqlContext context) : IRepository<Maintenance>
{
    private readonly SqlContext _context = context;

    public void Add(Maintenance entity)
    {
        _context.Maintenances.Add(entity);
    }

    public void Delete(Guid id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Maintenance> GetAll(Func<Maintenance, bool>? predicate = null)
    {
        throw new NotImplementedException();
    }

    public Maintenance? GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Save()
    {
        throw new NotImplementedException();
    }

    public void Update(Maintenance entity)
    {
        throw new NotImplementedException();
    }
}