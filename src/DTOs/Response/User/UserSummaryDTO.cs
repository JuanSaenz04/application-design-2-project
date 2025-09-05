namespace DTOs.Response.User;

public class UserSummaryDTO
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
}
