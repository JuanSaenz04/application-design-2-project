using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.User;

public record UserModificationDTO(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string Email
);
