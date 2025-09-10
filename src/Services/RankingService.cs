using AutoMapper;
using DataAccess.Interfaces;
using DTOs.Response.User;
using Services.Interfaces;
using Services.RankingStrategies;

namespace Services;

public class RankingService : IRankingService
{
    public IRankingStrategy ActiveStrategy { get; set; }
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public RankingService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        ActiveStrategy = new PointsPerAttractionStrategy(_userRepository.GetAllVisitors(), _mapper);
    }

    public IEnumerable<UserSummaryDTO> GetTop10RankedVisitors()
    {
        return ActiveStrategy.GetTop10RankedVisitors();
    }
}
