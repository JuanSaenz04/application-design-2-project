namespace DTOs.Response.User;

public record UserDetailDTO
(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email
);
