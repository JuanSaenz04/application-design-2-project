using DTOs.Response.User;

namespace Services.Interfaces;

public interface IRankingService
{
    IEnumerable<UserScoreDTO> GetTop10RankedVisitors();
}
