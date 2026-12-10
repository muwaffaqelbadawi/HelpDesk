using HelpDesk.Features.Tickets.Update;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Events.DomainEvents;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Tickets.Update;

public sealed class TicketUpdatedEventDispatcherTests
{
    [Fact]
    public async Task Should_dispatch_ticket_updated_event()
    {
        // Arrange
        var serviceProvider = new Mock<IServiceProvider>();
        var dateTimeService = new Mock<IDateTimeService>();
        var logger = new Mock<ILogger<TicketUpdatedEventDispatcherTests>>();

        // Mock user context to return a specific user ID
        var userId = Guid.NewGuid();

        // Create a real user with the same userId
        var user = new ApplicationUser { Id = userId };

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        // ticket ID
        var ticketId = Guid.NewGuid();

        var ticketUpdatedEvent = new TicketUpdatedEvent(
            userId,
            ticketId,
            now);

        // Handler
        var handler = new Mock<IDomainEventHandler<TicketUpdatedEvent>>();

        // Mock service provider
        serviceProvider
            .Setup(s => s.GetService(
                typeof(IEnumerable<IDomainEventHandler<TicketUpdatedEvent>>)))
            .Returns(new[]
            {
                handler.Object
            });

        // SUT (System Under Test)
        var sut = new DomainEventDispatcher(serviceProvider.Object);

        // Act
        await sut.DispatchAsync(
            ticketUpdatedEvent,
            CancellationToken.None);

        // Assert
        handler.Verify(
            x => x.HandleAsync(
                ticketUpdatedEvent,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
