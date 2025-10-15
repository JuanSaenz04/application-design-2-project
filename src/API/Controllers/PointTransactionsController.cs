using API.Filters;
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
}
