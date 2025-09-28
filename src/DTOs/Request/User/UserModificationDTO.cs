namespace DTOs.Request.User;

public record UserModificationDTO(
    string FirstName,
    string LastName,
    string Email
);
