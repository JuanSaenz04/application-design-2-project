using API.Filters;
using DTOs.Request.Reward;
using DTOs.Response.PointTransaction;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("point-transactions")]
[RoleAuthorize]
public class PointTransactionController(
    IPointTransactionService pointTransactionService,
    ICurrentUserService currentUserService) : ControllerBase
{
    [HttpGet]
    public ActionResult<GetPointTransactionsResponseDTO> GetPointTransactions()
    {
        var currentUserId = currentUserService.GetCurrentUserId();
        var dto = pointTransactionService.GetTransactionsForUser(currentUserId);

        return Ok(dto);
    }

    [HttpPost]
    public ActionResult AddRewardTrade([FromBody] RewardIdDTO dto)
    {
        var currentUserId = currentUserService.GetCurrentUserId();
        pointTransactionService.AddRewardTrade(currentUserId, dto);
        return NoContent();
    }
}
