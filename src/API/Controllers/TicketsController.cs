using API.Filters;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("tickets")]
[Produces("application/json")]
public class TicketsController(ITicketService ticketService, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly ITicketService _ticketService = ticketService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    /// <summary>
    /// Obtiene un listado de todos los tickets del usuario autenticado.
    /// </summary>
    /// <returns>El listado de tickets.</returns>
    /// <response code="200">Listado de tickets obtenido exitosamente.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpGet]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<TicketSummaryDTO>> GetTickets()
    {
        var userId = _currentUserService.GetCurrentUserId();
        var tickets = _ticketService.GetTickets(userId);
        return Ok(tickets);
    }

    /// <summary>
    /// Compra un ticket para el usuario autenticado.
    /// </summary>
    /// <param name="dto">Los datos del ticket a comprar.</param>
    /// <returns>El id del ticket comprado.</returns>
    /// <response code="201">Ticket comprado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    [HttpPost]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TicketCreatedResponseDTO> BuyTicket([FromBody] TicketCreationDTO dto)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var ticketId = _ticketService.BuyTicket(dto, userId);
        var responseDto = new TicketCreatedResponseDTO(ticketId);
        return CreatedAtAction(nameof(GetTicketById), new { ticketId }, responseDto);
    }

    /// <summary>
    /// Compra un ticket especial para el usuario autenticado.
    /// </summary>
    /// <param name="dto">Los datos del ticket a comprar.</param>
    /// <returns>El id del ticket comprado.</returns>
    /// <response code="201">Ticket comprado exitosamente.</response>
    /// <response code="400">Datos de entrada inválidos.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">El evento asociado no existe.</response>
    [HttpPost("special")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TicketCreatedResponseDTO> BuySpecialTicket([FromBody] SpecialTicketCreationDTO dto)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var ticketId = _ticketService.BuySpecialTicket(dto, userId);
        var responseDto = new TicketCreatedResponseDTO(ticketId);
        return CreatedAtAction(nameof(GetTicketById), new { ticketId }, responseDto);
    }

    /// <summary>
    /// Obtiene el detalle de un ticket por su ID, siempre que pertenezca al usuario autenticado.
    /// </summary>
    /// <param name="ticketId">El id del ticket.</param>
    /// <returns>El detalle del ticket.</returns>
    /// <response code="200">Detalle del ticket obtenido exitosamente.</response>
    /// <response code="400">ID de ticket inválido.</response>
    /// <response code="401">Usuario no autenticado.</response>
    /// <response code="404">Ticket no encontrado o no pertenece al usuario autenticado.</response>
    [HttpGet("{ticketId}")]
    [RoleAuthorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TicketDetailDTO> GetTicketById([FromRoute] Guid ticketId)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var ticket = _ticketService.GetTicketById(ticketId, userId);
        return Ok(ticket);
    }
}
