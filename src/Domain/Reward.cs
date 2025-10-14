using Domain.Enums;

namespace Domain;

public class Reward
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Cost { get; set; } = 0;
    public int Quantity { get; set; } = 0;
    public MembershipLevel? MembershipLevelRequired { get; set; }
    public Guid RewardId { get; set;  }

    public Reward()
    {
    }

    public Reward(string name)
        : this()
    {
        Name = name;
    }
}
