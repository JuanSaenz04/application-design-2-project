using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.User;

public record LoginRequestDTO(
    [Required] string Email,
    [Required] string Password
);
