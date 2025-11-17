using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class IncidentRepository(SqlContext context) : IRepository<Incident>
{
    private readonly SqlContext _context = context;
    public IEnumerable<Incident> GetAll(Func<Incident, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Incidents;
        }

        return _context.Incidents.Where(predicate);
    }

    public Incident? GetById(Guid id)
    {
        return _context.Incidents.Find(id);
    }

    public void Add(Incident entity)
    {
        _context.Incidents.Add(entity);
    }

    public void Update(Incident entity)
    {
        _context.Incidents.Update(entity);
    }

    public void Delete(Guid id)
    {
        var incident = _context.Incidents
            .Include(i => i.Maintenances)
            .FirstOrDefault(i => i.IncidentId == id);
        if (incident is not null)
        {
            _context.Incidents.Remove(incident);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
