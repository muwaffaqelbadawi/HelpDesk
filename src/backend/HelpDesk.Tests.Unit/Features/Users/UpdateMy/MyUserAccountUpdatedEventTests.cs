using HelpDesk.Features.Users.UpdateMy;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Users.UpdateMy;

public sealed class MyUserAccountUpdatedEventTests
{
    [Fact]
    public async Task Should_publish_my_user_account_updated_event()
    {
        // Arrange
        var repository = new Mock<IUserRepository>();
        var logger = new Mock<ILogger<MyAccountUpdatedEventHandler>>();

        // Mock user ID
        var userId = Guid.NewGuid();

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        // User
        var user = new ApplicationUser { Id = userId };

        // Domain event
        var @event = new MyAccountUpdatedEvent(
            userId,
            now);

        // SUT (System Under Test)
        var sut = new MyAccountUpdatedEventHandler(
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
