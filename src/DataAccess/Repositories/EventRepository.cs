using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class EventRepository(SqlContext context) : IRepository<Event>
{
    private readonly SqlContext _context = context;

    public IEnumerable<Event> GetAll()
    {
        return _context.Events
            .Include(a => a.Attractions)
            .ToList();
    }

    public Event? GetById(Guid id)
    {
        return _context.Events.Find(id);
    }

    public void Add(Event entity)
    {
        _context.Events.Add(entity);
        _context.SaveChanges();
    }

    public void Update(Event entity)
    {
        _context.Events.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(Guid id)
    {
        var _event = _context.Events.Find(id);
        if(_event is not null)
        {
            _context.Events.Remove(_event);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
