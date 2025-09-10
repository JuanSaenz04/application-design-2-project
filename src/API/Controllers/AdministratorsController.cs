using DTOs.Request.User;
using DTOs.Response.User;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("administrators")]
public class AdministratorsController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpGet]
    public ActionResult<IEnumerable<UserSummaryDTO>> GetAdministrators()
    {
        var admins = _userService.GetAdministrators();
        return Ok(admins);
    }

    [HttpPost]
    public ActionResult AddAdministrator([FromBody] UserCreationDTO dto)
    {
        _userService.AddAdministrator(dto);
        return Created();
    }

    [HttpGet("{adminId}")]
    public ActionResult<UserDetailDTO> GetAdministratorById([FromRoute] Guid adminId)
    {
        var admin = _userService.GetAdministratorById(adminId);
        return Ok(admin);
    }
}
