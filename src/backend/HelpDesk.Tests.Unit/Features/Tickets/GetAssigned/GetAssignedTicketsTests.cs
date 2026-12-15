using HelpDesk.Features.Tickets.GetAssigned.Admin;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Tickets.GetAssigned;

public sealed class GetAssignedTicketsTests
{
    [Fact]
    public async Task Should_get_Assigned_tickets()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var ticketReader = new Mock<ITicketReader>();
        var logger = new Mock<ILogger<GetAssignedTicketsHandler>>();

        // SUT (System Under Test)
        var handler = new GetAssignedTicketsHandler(
            userContext.Object,
            ticketReader.Object,
            logger.Object);

        // userId
        var userId = Guid.NewGuid();

        userContext
            .Setup(x => x.GuidUserId)
            .Returns(userId);

        // ticketData
        IReadOnlyCollection<TicketData> ticketData = [];

        // Prepare expected assigned tickets for assertion
        var expectedAssignedTickets = new GetAssignedTicketsResponse(ticketData);

        // Mock ticket reader to return the expected ticket data
        ticketReader
            .Setup(x => x.GetAssignedTicketsAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticketData);

        // Act
        var result = await handler.HandleAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedAssignedTickets, result);

        ticketReader.Verify(
            x => x
                .GetAssignedTicketsAsync(
                    It.IsAny<CancellationToken>()),
                    Times.Once);
    }
}
