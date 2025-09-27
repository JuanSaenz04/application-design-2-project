using DTOs.Request.User;
using DTOs.Response.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("users")]
[Authorize(Roles = "Administrator")]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpGet]
    public ActionResult<IEnumerable<UserSummaryDTO>> GetUserSummariesList()
    {
        var users = _userService.GetUserSummariesList();
        return Ok(users);
    }

    [HttpPost]
    public ActionResult<UserCreatedResponseDTO> AddUserWithRoles([FromBody] UserCreationDTO dto)
    {
        var userId = _userService.AddUserWithRoles(dto);
        var responseDto = new UserCreatedResponseDTO(userId);
        return CreatedAtAction(nameof(GetUserById), new { userId }, responseDto);
    }

    [HttpPost("signup")]
    [AllowAnonymous]
    public ActionResult<UserCreatedResponseDTO> SignupVisitor([FromBody] VisitorSignupDTO dto)
    {
        var userId = _userService.SignupVisitor(dto);
        var responseDto = new UserCreatedResponseDTO(userId);

        return CreatedAtAction(nameof(GetUserById), new { userId }, responseDto);
    }

    [HttpGet("{userId}")]
    public ActionResult<UserDetailDTO> GetUserById([FromRoute] Guid userId)
    {
        var user = _userService.GetUserById(userId);
        return Ok(user);
    }

    [HttpPut("{userId}")]
    [Authorize]
    public IActionResult UpdateUser([FromRoute] Guid userId, [FromBody] UserModificationDTO dto)
    {
        _userService.UpdateUser(userId, dto);
        return NoContent();
    }
}
