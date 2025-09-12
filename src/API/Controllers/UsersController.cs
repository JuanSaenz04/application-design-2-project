using DTOs.Request.User;
using DTOs.Response.User;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("users")]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost("signup")]
    public ActionResult SignupVisitor([FromBody] VisitorSignupDTO dto)
    {
        _userService.SignupVisitor(dto);
        return Created();
    }

    [HttpGet("{userId}")]
    public ActionResult<UserDetailDTO> GetUserById([FromRoute] Guid userId)
    {
        var user = _userService.GetUserById(userId);
        return Ok(user);
    }
}
