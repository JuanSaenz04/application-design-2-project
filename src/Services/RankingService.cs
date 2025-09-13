using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using DTOs.Response.User;
using Services.Interfaces;
using Services.RankingStrategies;

namespace Services;

public class RankingService : IRankingService
{
    public IRankingStrategy ActiveStrategy { get; set; }
    private readonly IRepository<Visit> _visitRepository;
    private readonly IMapper _mapper;

    public RankingService(IRepository<Visit> userRepository, IMapper mapper)
    {
        _visitRepository = userRepository;
        _mapper = mapper;
        ActiveStrategy = new PointsPerAttractionStrategy(_visitRepository, _mapper);
    }

    public IEnumerable<UserSummaryDTO> GetTop10RankedVisitors()
    {
        // For now we'll call it with a fixed date,
        // but it should use the last time the rankings were calculated.
        return ActiveStrategy.GetTop10RankedVisitors(DateTimeOffset.Now.AddMonths(-1));
    }
}
