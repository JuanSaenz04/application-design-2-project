using API.Filters;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController(ITicketService ticketService, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly ITicketService _ticketService = ticketService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpGet]
    [RoleAuthorize]
    public ActionResult<IEnumerable<TicketSummaryDTO>> GetTickets()
    {
        var userId = _currentUserService.GetCurrentUserId();
        var tickets = _ticketService.GetTickets(userId);
        return Ok(tickets);
    }

    [HttpPost]
    [RoleAuthorize]
    public ActionResult<TicketCreatedResponseDTO> BuyTicket([FromBody] TicketCreationDTO dto)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var ticketId = _ticketService.BuyTicket(dto, userId);
        var responseDto = new TicketCreatedResponseDTO(ticketId);
        return CreatedAtAction(nameof(GetTicketById), new { ticketId }, responseDto);
    }

    [HttpPost("special")]
    [RoleAuthorize]
    public ActionResult<TicketCreatedResponseDTO> BuySpecialTicket([FromBody] SpecialTicketCreationDTO dto)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var ticketId = _ticketService.BuySpecialTicket(dto, userId);
        var responseDto = new TicketCreatedResponseDTO(ticketId);
        return CreatedAtAction(nameof(GetTicketById), new { ticketId }, responseDto);
    }

    [HttpGet("{ticketId}")]
    [RoleAuthorize]
    public ActionResult<TicketDetailDTO> GetTicketById([FromRoute] Guid ticketId)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var ticket = _ticketService.GetTicketById(ticketId, userId);
        return Ok(ticket);
    }
}
