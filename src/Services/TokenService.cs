using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DTOs.Response.User;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Services.Interfaces;

namespace Services;

public class TokenService : ITokenService
{
    private readonly SymmetricSecurityKey _secretKey;
    private readonly string _issuer;
    private readonly string _audience;

    public TokenService(IConfiguration config)
    {
        if (string.IsNullOrEmpty(config["Jwt:Key"]))
        {
            throw new ArgumentException("JWT Key is not configured.");
        }

        if (string.IsNullOrEmpty(config["Jwt:Issuer"]))
        {
            throw new ArgumentException("JWT Issuer is not configured.");
        }

        if (string.IsNullOrEmpty(config["Jwt:Audience"]))
        {
            throw new ArgumentException("JWT Audience is not configured.");
        }

        _secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        _issuer = config["Jwt:Issuer"]!;
        _audience = config["Jwt:Audience"]!;
    }

    public string GenerateToken(UserDetailDTO user)
    {
        var claims = new List<Claim>
        {
            new (JwtRegisteredClaimNames.NameId, user.UserId.ToString()),
            new (JwtRegisteredClaimNames.Email, user.Email),
        };

        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.Name));
        }

        var creds = new SigningCredentials(_secretKey, SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = _issuer,
            Audience = _audience,
            SigningCredentials = creds,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}
