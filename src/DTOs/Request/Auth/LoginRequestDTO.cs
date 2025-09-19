using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Auth;

public record LoginRequestDTO(
    [Required] string Email,
    [Required] string Password
);
