using DTOs.Response.User;

namespace DTOs.Response.Ranking;

public record ScoreBoardDTO(IEnumerable<UserScoreDTO> TopVisitors);
