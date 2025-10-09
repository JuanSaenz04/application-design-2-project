namespace DTOs.Response.Ranking;

public record AvailableStrategiesDTO(
    string ActiveStrategy,
    IEnumerable<string> AvailableStrategies
);
