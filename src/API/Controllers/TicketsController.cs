using DTOs.Request.Ticket;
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

    [HttpPost]
    public ActionResult<TicketCreatedResponseDTO> BuyTicket([FromBody] TicketCreationDTO dto, Guid userId)
    {
        var ticketId = _ticketService.BuyTicket(dto, userId);
        var responseDto = new TicketCreatedResponseDTO(ticketId);
        return CreatedAtAction(nameof(GetTicketById), new { ticketId }, responseDto);
    }

    [HttpGet("{ticketId}")]
    public ActionResult<TicketDetailDTO> GetTicketById([FromRoute] Guid ticketId, Guid userId)
    {
        var ticket = _ticketService.GetTicketById(ticketId, userId);
        return Ok(ticket);
    }
}
