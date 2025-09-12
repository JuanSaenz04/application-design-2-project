namespace DTOs.Request.User;

public record VisitorSignupDTO
(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateTimeOffset DateOfBirth
);
