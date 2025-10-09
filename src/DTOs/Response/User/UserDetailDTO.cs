using DTOs.Response.Role;

namespace DTOs.Response.User;

public record UserDetailDTO
(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    IEnumerable<RoleDTO> Roles,
    DateTimeOffset? BirthDate = null,
    string? MembershipLevel = null
);
