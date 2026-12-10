using HelpDesk.Features.Users.Update;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Users.Update;

public sealed class UserAccountUpdatedEventTests
{
    [Fact]
    public async Task Should_publish_user_account_updated_event()
    {
        // Arrange
        var repository = new Mock<IUserRepository>();
        var logger = new Mock<ILogger<UserAccountUpdatedEventHandler>>();

        // Mock user ID
        var userId = Guid.NewGuid();

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        // User
        var user = new ApplicationUser { Id = userId };

        // Domain event
        var @event = new UserAccountUpdatedEvent(
            userId,
            now);

        // SUT (System Under Test)
        var sut = new UserAccountUpdatedEventHandler(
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
                    It.IsAny<UserHistoryType>(),
                    It.IsAny<DateTimeOffset>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
    }
}
