using API.Filters;
using DTOs.Request.User;
using DTOs.Response.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("users")]
[Produces("application/json")]
public class UsersController(IUserService userService, ITicketService ticketService, ICurrentUserService currentUserService) : ControllerBase
{
    /// <summary>
    /// Obtiene la lista de resúmenes de todos los usuarios.
    /// </summary>
    /// <returns>La lista de resúmenes de usuarios.</returns>
    /// <response code="200">Lista obtenida correctamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    [HttpGet]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IEnumerable<UserSummaryDTO>> GetUserSummariesList()
    {
        var users = userService.GetUserSummariesList();
        return Ok(users);
    }

    /// <summary>
    /// Crea un nuevo usuario con roles específicos.
    /// </summary>
    /// <param name="dto">Los datos del usuario a crear.</param>
    /// <returns>El ID del usuario creado.</returns>
    /// <response code="201">Usuario creado correctamente.</response>
    /// <response code="400">Los datos proporcionados no son válidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="409">Ya existe un usuario con el mismo email.</response>
    [HttpPost]
    [RoleAuthorize(Roles = "Administrator")]
    public ActionResult<UserCreatedResponseDTO> AddUserWithRoles([FromBody] UserCreationDTO dto)
    {
        var userId = userService.AddUserWithRoles(dto);
        ticketService.CreateNFC(userId);
        var responseDto = new UserCreatedResponseDTO(userId);
        return CreatedAtAction(nameof(GetUserById), new { userId }, responseDto);
    }

    /// <summary>
    /// Registra un nuevo visitante (usuario con rol "Visitor").
    /// </summary>
    /// <param name="dto">Los datos del visitante a registrar.</param>
    /// <returns>El ID del visitante registrado.</returns>
    /// <response code="201">Visitante registrado correctamente.</response>
    /// <response code="400">Los datos proporcionados no son válidos.</response>
    /// <response code="409">Ya existe un usuario con el mismo email.</response>
    [HttpPost("signup")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<UserCreatedResponseDTO> SignupVisitor([FromBody] VisitorSignupDTO dto)
    {
        var userId = userService.SignupVisitor(dto);
        ticketService.CreateNFC(userId);
        var responseDto = new UserCreatedResponseDTO(userId);

        return CreatedAtAction(nameof(GetUserById), new { userId }, responseDto);
    }

    /// <summary>
    /// Obtiene los detalles de un usuario por su ID.
    /// </summary>
    /// <param name="userId">El ID del usuario.</param>
    /// <returns>El detalle del usuario.</returns>
    /// <response code="200">Usuario obtenido correctamente.</response>
    /// <response code="400">El ID proporcionado no es válido.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">No se encontró un usuario con el ID proporcionado.</response>
    [HttpGet("{userId}")]
    [RoleAuthorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<UserDetailDTO> GetUserById([FromRoute] Guid userId)
    {
        var user = userService.GetUserById(userId);
        return Ok(user);
    }

    /// <summary>
    /// Actualiza la información de un usuario específico.
    /// </summary>
    /// <param name="dto">Los nuevos datos del usuario.</param>
    /// <returns>Sin contenido.</returns>
    /// <response code="204">Usuario actualizado correctamente.</response>
    /// <response code="400">El ID proporcionado no es válido o los datos no son correctos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="403">Usuario no dispone de los permisos necesarios.</response>
    /// <response code="404">No se encontró un usuario con el ID proporcionado.</response>
    /// <response code="409">Ya existe un usuario con el mismo email.</response>
    [HttpPut("profile")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult UpdateUser([FromBody] UserModificationDTO dto)
    {
        var requesterId = currentUserService.GetCurrentUserId();
        userService.UpdateUser(requesterId, dto);
        return NoContent();
    }

    /// <summary>
    /// Obtiene el perfil del usuario autenticado.
    /// </summary>
    /// <returns>El perfil del usuario autenticado.</returns>
    /// <response code="200">Perfil obtenido correctamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpGet("profile")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<UserDetailDTO> GetProfile()
    {
        var userId = currentUserService.GetCurrentUserId();
        var user = userService.GetUserById(userId);
        return Ok(user);
    }
}
