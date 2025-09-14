using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Repositories;

public class ScoreRepository(SqlContext context) : IRepository<Score>
{
    public void Add(Score entity)
    {
        context.Scores.Add(entity);
    }

    public void Delete(Guid id)
    {
        var score = context.Scores.Find(id);
        if (score is not null)
        {
            context.Scores.Remove(score);
        }
    }

    public IEnumerable<Score> GetAll(Func<Score, bool>? predicate = null)
    {
        if (predicate is null)
        {
            return context.Scores;
        }

        return context.Scores.Where(predicate);
    }

    public Score? GetById(Guid id)
    {
        return context.Scores.Find(id);
    }

    public void Save()
    {
        context.SaveChanges();
    }

    public void Update(Score entity)
    {
        context.Scores.Update(entity);
    }
}
