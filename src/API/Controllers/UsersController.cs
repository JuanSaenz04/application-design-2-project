using API.Filters;
using DTOs.Request.User;
using DTOs.Response.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("users")]
[RoleAuthorize(Roles = "Administrator")]
public class UsersController(IUserService userService, ITicketService ticketService, ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<UserSummaryDTO>> GetUserSummariesList()
    {
        var users = userService.GetUserSummariesList();
        return Ok(users);
    }

    [HttpPost]
    public ActionResult<UserCreatedResponseDTO> AddUserWithRoles([FromBody] UserCreationDTO dto)
    {
        var userId = userService.AddUserWithRoles(dto);
        ticketService.CreateNFC(userId);
        var responseDto = new UserCreatedResponseDTO(userId);
        return CreatedAtAction(nameof(GetUserById), new { userId }, responseDto);
    }

    [HttpPost("signup")]
    [AllowAnonymous]
    public ActionResult<UserCreatedResponseDTO> SignupVisitor([FromBody] VisitorSignupDTO dto)
    {
        var userId = userService.SignupVisitor(dto);
        ticketService.CreateNFC(userId);
        var responseDto = new UserCreatedResponseDTO(userId);

        return CreatedAtAction(nameof(GetUserById), new { userId }, responseDto);
    }

    [HttpGet("{userId}")]
    public ActionResult<UserDetailDTO> GetUserById([FromRoute] Guid userId)
    {
        var user = userService.GetUserById(userId);
        return Ok(user);
    }

    [HttpPut("{userId}")]
    [RoleAuthorize]
    public IActionResult UpdateUser([FromRoute] Guid userId, [FromBody] UserModificationDTO dto)
    {
        var requesterId = currentUserService.GetCurrentUserId();
        userService.UpdateUser(userId, requesterId, dto);
        return NoContent();
    }

    [HttpGet("profile")]
    [RoleAuthorize]
    public ActionResult<UserDetailDTO> GetProfile()
    {
        var userId = currentUserService.GetCurrentUserId();
        var user = userService.GetUserById(userId);
        return Ok(user);
    }
}
