namespace DTOs.Response.Reward;

public record RewardDetailDTO(
    Guid RewardId,
    string Name,
    string Description,
    int Cost,
    int Quantity,
    string? MembershipLevelRequired = null
);
