using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class RewardRepository(SqlContext context) : IRepository<Reward>
{
    public void Add(Reward entity)
    {
        context.Rewards.Add(entity);
    }

    public void Delete(Guid id)
    {
        var reward = context.Rewards.Find(id);
        if (reward is not null)
        {
            context.Rewards.Remove(reward);
        }
    }

    public IEnumerable<Reward> GetAll(Func<Reward, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return context.Rewards;
        }

        return context.Rewards.Where(predicate);
    }

    public Reward? GetById(Guid id)
    {
        return context.Rewards.Find(id);
    }

    public void Save()
    {
        context.SaveChanges();
    }

    public void Update(Reward entity)
    {
        context.Rewards.Update(entity);
    }
}
