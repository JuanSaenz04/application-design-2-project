using API.Controllers;
using Domain.Enums;
using DTOs.Request.Ticket;
using DTOs.Response.Ticket;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class TicketControllerTest
{
    private Mock<ITicketService> _mockTicketService = null!;
    private Mock<ICurrentUserService> _mockCurrentUserService = null!;
    private TicketsController _controller = null!;
    private Guid _testUserId;

    [TestInitialize]
    public void Setup()
    {
        _mockTicketService = new Mock<ITicketService>();
        _mockCurrentUserService = new Mock<ICurrentUserService>();

        _testUserId = Guid.NewGuid();
        _mockCurrentUserService.Setup(s => s.GetCurrentUserId()).Returns(_testUserId);

        _controller = new TicketsController(_mockTicketService.Object, _mockCurrentUserService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<TicketsController>(_controller);
    }

    [TestMethod]
    public void GetTickets_ReturnsListOfTickets()
    {
        var result = _controller.GetTickets();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockTicketService.Verify(s => s.GetTickets(_testUserId), Times.Once);
    }

    [TestMethod]
    public void BuyTicket_CallsBuyTicket()
    {
        var dto = new TicketCreationDTO
        {
            VisitDate = DateTimeOffset.Now,
            Type = TicketType.QR
        };

        var result = _controller.BuyTicket(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _mockTicketService.Verify(s => s.BuyTicket(dto, _testUserId), Times.Once);
    }

    [TestMethod]
    public void GetTicketById_ReturnsTicketDetail()
    {
        var ticketId = Guid.NewGuid();
        var result = _controller.GetTicketById(ticketId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockTicketService.Verify(s => s.GetTicketById(ticketId, _testUserId), Times.Once);
    }
}
