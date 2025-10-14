using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Reward;

public class RewardCreationDTO
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Description { get; set; } = string.Empty;
    [Required]
    public int Cost { get; set; } = 0;
    [Required]
    public int Quantity { get; set; } = 0;
    public string? MembershipLevelRequired { get; set; }
}
