using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class PointTransactionRepository(SqlContext context) : IRepository<PointTransaction>
{
    public void Add(PointTransaction entity)
    {
        context.PointTransactions.Add(entity);
    }

    public void Delete(Guid id)
    {
        var entity = context.PointTransactions.Find(id);
        if (entity != null)
        {
            context.PointTransactions.Remove(entity);
        }
    }

    public IEnumerable<PointTransaction> GetAll(Func<PointTransaction, bool>? predicate = null)
    {
        if (predicate == null)
        {
            return context.PointTransactions;
        }

        return context.PointTransactions.Where(predicate);
    }

    public PointTransaction? GetById(Guid id)
    {
        return context.PointTransactions.Find(id);
    }

    public void Save()
    {
        context.SaveChanges();
    }

    public void Update(PointTransaction entity)
    {
        context.PointTransactions.Update(entity);
    }
}
