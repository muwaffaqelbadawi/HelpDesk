using HelpDesk.Features.Users.Create;
using HelpDesk.Shared.Events.DomainEvents;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Tests.Unit.TestData;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Users.Create;

public sealed class UserAccountCreatedEventDispatcherTests
{
    [Fact]
    public async Task Should_dispatch_user_account_created_event()
    {
        // Arrange
        var serviceProvider = new Mock<IServiceProvider>();
        var dateTimeService = new Mock<IDateTimeService>();

        // Mock user context to return a specific user ID
        var userId = Guid.NewGuid();

        // Create a real user with the same userId
        var user = TestUser.CreateUserCommand(userId);

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        dateTimeService
            .SetupGet(x => x.UtcNow)
            .Returns(now);

        var userAccountCreatedEvent = new UserAccountCreatedEvent(
            userId,
            user.UserName!,
            user.Email!,
            "tempPassword",
            "resetPasswordLink",
            "LinkExpiration",
            now);

        // Handler
        var handler = new Mock<IDomainEventHandler<UserAccountCreatedEvent>>();

        // Mock service provider
        serviceProvider
            .Setup(x => x.GetService(
                typeof(IEnumerable<IDomainEventHandler<UserAccountCreatedEvent>>)))
            .Returns(new[]
            {
                handler.Object
            });

        // SUT (System Under Test)
        var sut = new DomainEventDispatcher(serviceProvider.Object);

        // Act
        await sut.DispatchAsync(
            userAccountCreatedEvent,
            CancellationToken.None);

        // Assert
        handler.Verify(
            x => x.HandleAsync(
            userAccountCreatedEvent,
            It.IsAny<CancellationToken>()),
        Times.Once);
    }
}
