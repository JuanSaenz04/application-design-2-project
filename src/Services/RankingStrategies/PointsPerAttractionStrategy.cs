using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Response.User;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerAttractionStrategy(IRepository<Visit> visitRepository, IMapper mapper) : IRankingStrategy
{
    public IEnumerable<UserSummaryDTO> GetTop10RankedVisitors(DateTimeOffset since)
    {
        var top10 = visitRepository
            .GetAll(v => v.EntryTime >= since)
            .GroupBy(v => v.Visitor)
            .Select(g => new
            {
                Visitor = g.Key,
                TotalPoints = g.Sum(v => v.AttractionVisited.Type switch
                {
                    AttractionType.InteractiveZone => 5,
                    AttractionType.Show => 10,
                    AttractionType.Simulator => 20,
                    AttractionType.RollerCoaster => 30,
                    _ => 0
                })
            })
            .OrderByDescending(x => x.TotalPoints)
            .Take(10)
            .Select(x => x.Visitor);

        return mapper.Map<IEnumerable<UserSummaryDTO>>(top10);
    }
}
