using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class AttractionRepository(SqlContext context) : IRepository<Attraction>
{
    private readonly SqlContext _context = context;

    public IEnumerable<Attraction> GetAll(Func<Attraction, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Attractions;
        }

        return _context.Attractions
            .Where(predicate);
    }

    public Attraction? GetById(Guid id)
    {
        return _context.Attractions
            .Include(a => a.Incidents)
            .Include(a => a.Visits)
            .FirstOrDefault(a => a.AttractionId == id);
    }

    public void Add(Attraction entity)
    {
        _context.Attractions.Add(entity);
    }

    public void Update(Attraction entity)
    {
        _context.Attractions.Update(entity);
    }

    public void Delete(Guid id)
    {
        var attraction = _context.Attractions.Find(id);
        if (attraction is not null)
        {
            _context.Attractions.Remove(attraction);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
