using AutoMapper;
using Domain;
using DTOs.Response.User;
using Services.Interfaces;

namespace Services.RankingStrategies;

public class PointsPerAttractionStrategy(IEnumerable<Visitor> visitor, IMapper mapper) : IRankingStrategy
{
    public IEnumerable<UserSummaryDTO> GetTop10RankedVisitors()
    {
        // For now it just returns 10 random visitors
        var visitors = visitor
            .Take(10);

        return mapper.Map<IEnumerable<UserSummaryDTO>>(visitors);
    }
}
