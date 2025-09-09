using Domain;

namespace DataAccess.Interfaces;

public interface IEventRepository : IRepository<Event>
{
    Event? GetById(Guid id);
}
