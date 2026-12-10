using HelpDesk.Features.Tickets.Delete;
using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Tickets.Delete;

public sealed class TicketDeletedEventTests
{
    [Fact]
    public async Task Should_publish_ticket_deleted_event()
    {
        // Arrange
        var repository = new Mock<ITicketRepository>();
        var logger = new Mock<ILogger<TicketDeletedEventHandler>>();

        // userId
        var userId = Guid.NewGuid();

        // ticketId
        var ticketId = Guid.NewGuid();

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        // occurredAt
        var occurredAt = now;

        // User
        var user = new ApplicationUser { Id = userId };

        // Domain event
        var @event = new TicketDeletedEvent(
            userId,
            ticketId,
            occurredAt);

        // SUT (System Under Test)
        var sut = new TicketDeletedEventHandler(
            repository.Object,
            logger.Object);

        // Act
        await sut.HandleAsync(
            @event,
            CancellationToken.None);

        // Assert
        repository.Verify(
            x => x.AddToHistory(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<TicketHistoryType>(),
                    It.IsAny<DateTimeOffset>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
    }
}
