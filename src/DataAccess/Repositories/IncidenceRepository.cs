using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class IncidenceRepository(SqlContext context) : IRepository<Incident>
{
    private readonly SqlContext _context = context;
    public IEnumerable<Incident> GetAll(Func<Incident, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Incidences;
        }

        return _context.Incidences.Where(predicate);
    }

    public Incident? GetById(Guid id)
    {
        return _context.Incidences.Find(id);
    }

    public void Add(Incident entity)
    {
        _context.Incidences.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Incident entity)
    {
        _context.Incidences.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var incidence = _context.Incidences.Find(id);
        if (incidence is not null)
        {
            _context.Incidences.Remove(incidence);
        }

        _context.SaveChanges();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
