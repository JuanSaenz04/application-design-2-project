using DTOs.Response.User;

namespace Services.Interfaces;

public interface IRankingStrategy
{
    IEnumerable<UserSummaryDTO> GetTop10RankedVisitors(DateTimeOffset since);
}
