using DTOs.Response.User;

namespace Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(UserDetailDTO user);
}
