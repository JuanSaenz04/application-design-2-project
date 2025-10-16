using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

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
        var maintenance = _context.Maintenances.Find(id);
        if (maintenance is not null)
        {
            _context.Maintenances.Remove(maintenance);
        }
    }

    public IEnumerable<Maintenance> GetAll(Func<Maintenance, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Maintenances;
        }

        return _context.Maintenances
            .Where(predicate);
    }

    public Maintenance? GetById(Guid id)
    {
        return _context.Maintenances
            .Include(m => m.Attraction)
            .Include(m => m.Incident)
            .FirstOrDefault(m => m.Id == id);
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    public void Update(Maintenance entity)
    {
        _context.Maintenances.Update(entity);
    }
}
