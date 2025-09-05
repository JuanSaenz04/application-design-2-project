using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class AttractionRepository : IRepository<Attraction>
{
    private readonly SqlContext _context;

    public AttractionRepository(SqlContext context)
    {
        _context = context;
    }

    public IEnumerable<Attraction> GetAll()
    {
        return _context.Attractions;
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
        if(attraction is not null)
        {
            _context.Attractions.Remove(attraction);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
