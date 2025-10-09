using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class EventRepository(SqlContext context) : IRepository<Event>
{
    private readonly SqlContext _context = context;

    public IEnumerable<Event> GetAll(Func<Event, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Events
                .Include(a => a.Attractions);
        }

        return _context.Events
            .Include(a => a.Attractions).Where(predicate);
    }

    public Event? GetById(Guid id)
    {
        return _context.Events.Include(e => e.Attractions)
            .FirstOrDefault(e => e.EventId == id);
    }

    public void Add(Event entity)
    {
        _context.Events.Add(entity);
    }

    public void Update(Event entity)
    {
        _context.Events.Update(entity);
    }

    public void Delete(Guid id)
    {
        var @event = _context.Events.Find(id);
        if (@event is not null)
        {
            _context.Events.Remove(@event);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
