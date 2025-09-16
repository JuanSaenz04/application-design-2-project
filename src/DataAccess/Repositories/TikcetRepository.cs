using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class TicketRepository(SqlContext context) : IRepository<Ticket>
{
    private readonly SqlContext _context = context;

    public void Add(Ticket entity)
    {
        _context.Tickets.Add(entity);
    }

    public void Delete(Guid id)
    {
        var ticket = _context.Tickets.Find(id);
        if (ticket is not null)
        {
            _context.Tickets.Remove(ticket);
        }
    }

    public IEnumerable<Ticket> GetAll(Func<Ticket, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Tickets
                .Include(t => t.Owner);
        }

        return _context.Tickets
            .Include(t => t.Owner)
            .Where(predicate);
    }

    public Ticket? GetById(Guid id)
    {
        return GetAll(t => t.TicketId == id).FirstOrDefault();
    }

    public void Update(Ticket entity)
    {
        _context.Tickets.Update(entity);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
