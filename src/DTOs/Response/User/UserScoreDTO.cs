namespace DTOs.Response.User;

public record UserScoreDTO(
    Guid UserId,
    string Email,
    int TotalScore);
