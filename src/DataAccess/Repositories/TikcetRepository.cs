using DataAccess.Interfaces;
using Domain;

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
        throw new NotImplementedException();
    }

    public IEnumerable<Ticket> GetAll(Func<Ticket, bool>? predicate = null)
    {
        throw new NotImplementedException();
    }

    public Ticket? GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Update(Ticket entity)
    {
        throw new NotImplementedException();
    }

    public void Save()
    {
        throw new NotImplementedException();
    }
}
