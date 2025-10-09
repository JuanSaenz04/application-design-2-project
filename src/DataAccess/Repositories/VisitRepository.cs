using DataAccess.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class VisitRepository(SqlContext context) : IRepository<Visit>
{
    private readonly SqlContext _context = context;

    public IEnumerable<Visit> GetAll(Func<Visit, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return _context.Visits
                .Include(v => v.AttractionVisited)
                .Include(v => v.Visitor)
                .Include(v => v.TicketUsed);
        }

        return _context.Visits
            .Include(v => v.AttractionVisited)
            .Include(v => v.Visitor)
            .Include(v => v.TicketUsed)
            .Where(predicate);
    }

    public Visit? GetById(Guid id)
    {
        return _context.Visits
            .Include(v => v.AttractionVisited)
            .Include(v => v.Visitor)
            .Include(v => v.TicketUsed)
            .FirstOrDefault(v => v.VisitId == id);
    }

    public void Add(Visit entity)
    {
        _context.Visits.Add(entity);
    }

    public void Update(Visit entity)
    {
        _context.Visits.Update(entity);
    }

    public void Delete(Guid id)
    {
        var visit = _context.Visits.Find(id);
        if (visit is not null)
        {
            _context.Visits.Remove(visit);
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
