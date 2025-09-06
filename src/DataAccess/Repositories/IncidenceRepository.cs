using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class IncidenceRepository(SqlContext context) : IRepository<Incidence>
{
    private readonly SqlContext _context = context;
    public IEnumerable<Incidence> GetAll()
    {
        return _context.Incidences.ToList();
    }

    public Incidence? GetById(Guid id)
    {
        return _context.Incidences.Find(id);
    }

    public void Add(Incidence entity)
    {
        _context.Incidences.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Incidence entity)
    {
        _context.Incidences.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var incidence = _context.Incidences.Find(id);
        if(incidence is not null)
        {
            _context.Incidences.Remove(incidence);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
