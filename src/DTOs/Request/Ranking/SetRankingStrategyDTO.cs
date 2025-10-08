using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Ranking;

public record SetRankingStrategyDTO([Required] string StrategyName);
