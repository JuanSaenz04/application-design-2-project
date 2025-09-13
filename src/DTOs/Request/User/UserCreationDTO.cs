namespace DTOs.Request.User;

public record UserCreationDTO(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    IEnumerable<string> Roles,
    DateTimeOffset? BirthDate = null,
    string? MembershipType = null
);
