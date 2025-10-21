using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Reward;

public class RewardIdDTO
{
    [Required]
    public Guid RewardId { get; set; }
}
