using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.User;

public record UserCreationDTO(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string Email,
    [Required] string Password,
    [Required] IEnumerable<string> Roles,
    DateTimeOffset? BirthDate = null,
    string? MembershipType = null
);
