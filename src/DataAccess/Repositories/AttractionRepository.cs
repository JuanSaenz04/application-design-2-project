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
            return _context.Attractions.Include(a => a.Incidents);
        }

        return _context.Attractions
            .Include(a => a.Incidents).Where(predicate);
    }

    public Attraction? GetById(Guid id)
    {
        return _context.Attractions.Find(id);
    }

    public void Add(Attraction entity)
    {
        _context.Attractions.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Attraction entity)
    {
        _context.Attractions.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var attraction = _context.Attractions.Find(id);
        if (attraction is not null)
        {
            _context.Attractions.Remove(attraction);
        }

        _context.SaveChanges();
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
