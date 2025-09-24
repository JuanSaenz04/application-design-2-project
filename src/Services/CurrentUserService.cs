using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Services.Exceptions;

namespace Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor)
{
    public Guid GetCurrentUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        throw new AuthenticationException("User is not authenticated.");
    }
}
