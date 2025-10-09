using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.User;

public record VisitorSignupDTO
(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string Email,
    [Required] string Password,
    [Required] DateTimeOffset BirthDate
);
