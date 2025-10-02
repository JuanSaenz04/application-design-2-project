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
[Produces("application/json")]
public class AuthController(IUserService userService, ITokenService tokenService) : ControllerBase
{
    /// <summary>
    /// Inicia sesión en el sistema.
    /// </summary>
    /// <param name="dto">Las credenciales del usuario.</param>
    /// <returns>El token de autenticación.</returns>
    /// <response code="200">Inicio de sesión exitoso.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Credenciales incorrectas.</response>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDTO> Login([FromBody] LoginRequestDTO dto)
    {
        var user = userService.GetUserByEmailIfPasswordIsCorrect(dto);
        var token = tokenService.GenerateToken(user);
        return Ok(new LoginResponseDTO(token));
    }
}
