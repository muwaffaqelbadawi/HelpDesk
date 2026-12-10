using HelpDesk.Features.Tickets.Create;
using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Tickets.Create;

public sealed class TicketCreatedEventTests
{
    [Fact]
    public async Task Should_publish_ticket_created_event()
    {
        // Arrange

        // Mock dependencies (substitutes)
        var repository = new Mock<ITicketRepository>();
        var logger = new Mock<ILogger<TicketCreatedEventHandler>>();

        // userId
        var userId = Guid.NewGuid();

        // ticketId
        var ticketId = Guid.NewGuid();

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        // User
        var user = new ApplicationUser
        {
            Id = userId
        };

        // Domain event
        var @event = new TicketCreatedEvent(
            userId,
            ticketId,
            now);

        // SUT (System Under Test)
        var sut = new TicketCreatedEventHandler(
            repository.Object,
            logger.Object);

        // Act
        await sut.HandleAsync(
            @event,
            CancellationToken.None);

        // Assert
        repository.Verify(
            x => x.AddToHistory(
                It.Is<Guid>(x => x == userId),
                It.Is<Guid>(x => x == ticketId),
                It.IsAny<TicketHistoryType>(),
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()),
                Times.Once);
    }
}
