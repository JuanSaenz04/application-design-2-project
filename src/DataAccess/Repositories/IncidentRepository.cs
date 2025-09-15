using DataAccess.Interfaces;
using Domain;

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
        _context.SaveChanges();
    }

    public void Update(Incident entity)
    {
        _context.Incidents.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var incidence = _context.Incidents.Find(id);
        if (incidence is not null)
        {
            _context.Incidents.Remove(incidence);
        }

        _context.SaveChanges();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
