using DTOs.Request.Auth;
using DTOs.Response.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using RouteAttribute = Microsoft.AspNetCore.Components.RouteAttribute;

namespace API.Controllers;

[ApiController]
[Route("/auth")]
[AllowAnonymous]
public class AuthController(IUserService userService, ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<LoginResponseDTO> Login([FromBody] LoginRequestDTO dto)
    {
        var user = userService.GetUserByEmailIfPasswordIsCorrect(dto);
        var token = tokenService.GenerateToken(user);
        return Ok(new LoginResponseDTO(token));
    }
}
