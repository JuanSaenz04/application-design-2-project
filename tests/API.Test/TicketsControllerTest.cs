using API.Controllers;
using Domain.Enums;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class TicketControllerTest
{
    private Mock<ITicketService> _mockTicketService = null!;
    private TicketsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockTicketService = new Mock<ITicketService>();
        _controller = new TicketsController(_mockTicketService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<TicketsController>(_controller);
    }

    [TestMethod]
    public void GetTickets_ReturnsListOfTickets()
    {
        var userId = Guid.NewGuid();

        var result = _controller.GetTickets(userId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockTicketService.Verify(s => s.GetTickets(userId), Times.Once);
    }

    [TestMethod]
    public void BuyTicket_CallsBuyTicket()
    {
        var userId = Guid.NewGuid();
        var dto = new TicketCreationDTO
        {
            VisitDate = DateTimeOffset.Now,
            Type = TicketType.QR
        };

        var result = _controller.BuyTicket(dto, userId);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _mockTicketService.Verify(s => s.BuyTicket(dto, userId), Times.Once);
    }

    [TestMethod]
    public void GetTicketById_ReturnsTicketDetail()
    {
        var userId = Guid.NewGuid();

        var ticketId = Guid.NewGuid();
        var result = _controller.GetTicketById(ticketId, userId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockTicketService.Verify(s => s.GetTicketById(ticketId, userId), Times.Once);
    }
}
