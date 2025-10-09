using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;

namespace API.Filters;

public class JwtAuthenticationFilter(IConfiguration configuration) : IAuthorizationFilter
{
    private readonly IConfiguration _configuration = configuration;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
        {
            return;
        }

        var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

        if (token == null)
        {
            return;
        }

        if (_configuration["Jwt:Key"] is null)
        {
            throw new Exception("JWT Key is not configured.");
        }

        if (_configuration["Jwt:Issuer"] is null)
        {
            throw new Exception("JWT Issuer is not configured.");
        }

        if (_configuration["Jwt:Audience"] is null)
        {
            throw new Exception("JWT Audience is not configured.");
        }

        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);

            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true
            }, out SecurityToken validatedToken);

            context.HttpContext.User = principal;
        }
        catch
        {
            // Validation failed, user remains anonymous.
        }
    }
}
