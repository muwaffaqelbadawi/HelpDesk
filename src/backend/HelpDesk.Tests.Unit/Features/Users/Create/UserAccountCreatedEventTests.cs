using HelpDesk.Features.Users.Create;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Tests.Unit.TestData;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HelpDesk.Tests.Unit.Features.Users.Create;

public sealed class UserAccountCreatedEventTests
{
    [Fact]
    public async Task Should_publish_user_account_created_event()
    {
        // Arrange
        var repository = new Mock<IUserRepository>();
        var logger = new Mock<ILogger<UserAccountCreatedEventHandler>>();

        // userId
        var userId = Guid.NewGuid();

        // Mock date time service to return a specific current time
        var now = new DateTimeOffset();

        // Mock temp password
        var tempPassword = string.Empty;

        // User
        var user = TestUser.CreateUser(userId);

        // Domain event
        var @event = new UserAccountCreatedEvent(
            UserId: userId,
            UserName: user.UserName!,
            Email: user.Email!,
            TempPassword: tempPassword,
            ChangePasswordLink: "changePasswordLink",
            ChangePasswordLinkExpiresAt: "changePasswordLinkExpiresAt",
            OccurredAt: now);

        // SUT (System Under Test)
        var sut = new UserAccountCreatedEventHandler(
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
