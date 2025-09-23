using DTOs.Response.Ticket;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController(ITicketService ticketService) : ControllerBase
{
    private readonly ITicketService _ticketService = ticketService;

    [HttpGet]
    public ActionResult<IEnumerable<TicketSummaryDTO>> GetTickets(Guid userId)
    {
        var tickets = _ticketService.GetTickets(userId);
        return Ok(tickets);
    }
}
