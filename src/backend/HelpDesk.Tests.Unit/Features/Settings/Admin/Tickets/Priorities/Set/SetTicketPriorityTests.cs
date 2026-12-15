using HelpDesk.Features.Settings.Admin.Tickets.Priorities.Set;
using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Settings.Admin.Tickets.Priorities.Set;

public sealed class SetTicketPriorityTests
{
    [Fact]
    public async Task Should_Set_ticket_priority()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var ticketRepository = new Mock<ITicketRepository>();
        var ticketReader = new Mock<ITicketReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<SetTicketPriorityHandler>>();

        var handler = new SetTicketPriorityHandler(
            userContext.Object,
            ticketRepository.Object,
            ticketReader.Object,
            dateTimeService.Object,
            dispatcher.Object,
            logger.Object);

        // updater ID
        var updaterId = Guid.NewGuid();

        userContext
            .SetupGet(x => x.GuidUserId)
            .Returns(updaterId);

        var userId = Guid.NewGuid();
        var ticketId = Guid.NewGuid();
        var priorityId = Guid.NewGuid();

        ticketReader
            .SetupSequence(x => x.GetTicketPriorityNameAsync(
                userId,
                ticketId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("Low")
            .ReturnsAsync("High");

        ticketRepository
            .Setup(x => x.UpdatePriorityAsync(
                userId,
                ticketId,
                priorityId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // now
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        var command = new SetTicketPriorityCommand(
            UserId: userId,
            TicketId: ticketId,
            PriorityId: priorityId);

        // Act
        var result = await handler.HandleAsync(
            command,
            CancellationToken.None);

        // Assert
        Assert.Equal("High", result.Priority);

        ticketRepository.Verify(
            x => x.UpdatePriorityAsync(
                userId,
                ticketId,
                priorityId,
                It.IsAny<CancellationToken>()),
            Times.Once());

        ticketReader.Verify(
            x => x.GetTicketPriorityNameAsync(
                userId,
                ticketId,
                It.IsAny<CancellationToken>()),
            Times.Exactly(2));

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.Is<TicketPrioritySetEvent>(
                    @event =>
                        @event.UpdaterId == updaterId &&
                        @event.TicketId == ticketId &&
                        @event.PreviousPriority == "Low" &&
                        @event.NewPriority == "High" &&
                        @event.OccurredAt == now),
                It.IsAny<CancellationToken>()),
            Times.Once());
    }

    [Fact]
    public async Task Should_Throw_TicketNotFoundException_When_Update_Affects_No_Rows()
    {
        // Arrange
        var userContext = new Mock<IUserContext>();
        var ticketRepository = new Mock<ITicketRepository>();
        var ticketReader = new Mock<ITicketReader>();
        var dateTimeService = new Mock<IDateTimeService>();
        var dispatcher = new Mock<IDomainEventDispatcher>();
        var logger = new Mock<ILogger<SetTicketPriorityHandler>>();

        var handler = new SetTicketPriorityHandler(
            userContext.Object,
            ticketRepository.Object,
            ticketReader.Object,
            dateTimeService.Object,
            dispatcher.Object,
            logger.Object);

        var userId = Guid.NewGuid();
        var ticketId = Guid.NewGuid();
        var priorityId = Guid.NewGuid();

        ticketReader
            .Setup(x => x.GetTicketPriorityNameAsync(
                userId,
                ticketId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync("Low");

        ticketRepository
            .Setup(x => x.UpdatePriorityAsync(
                userId,
                ticketId,
                priorityId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        var command = new SetTicketPriorityCommand(
            UserId: userId,
            TicketId: ticketId,
            PriorityId: priorityId);

        // Act & Assert
        await Assert.ThrowsAsync<TicketNotFoundException>(
            () => handler.HandleAsync(
                command,
                CancellationToken.None));

        // Verify
        ticketReader.Verify(
            x => x.GetTicketPriorityNameAsync(
                userId,
                ticketId,
                It.IsAny<CancellationToken>()),
            Times.Once());

        ticketRepository.Verify(
            x => x.UpdatePriorityAsync(
                userId,
                ticketId,
                priorityId,
                It.IsAny<CancellationToken>()),
            Times.Once());

        dispatcher.Verify(
            x => x.DispatchAsync(
                It.IsAny<IDomainEvent>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }
}
