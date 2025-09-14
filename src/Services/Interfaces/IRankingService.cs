using DTOs.Response.User;

namespace Services.Interfaces;

public interface IRankingService
{
    IRankingStrategy ActiveStrategy { get; set; }
    IEnumerable<UserScoreDTO> GetTop10RankedVisitors();
}
