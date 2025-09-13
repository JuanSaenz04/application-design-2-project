using DTOs.Response.User;

namespace Services.Interfaces;

public interface IRankingService
{
    IRankingStrategy ActiveStrategy { get; set; }
    IEnumerable<UserSummaryDTO> GetTop10RankedVisitors(DateTimeOffset asOf);
}
